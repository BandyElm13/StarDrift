using UnityEngine;

public class GunPickUp : MonoBehaviour
{
    float speed = 90f;
    [SerializeField] GameObject bruh;
    [SerializeField] GameObject playerbruh;
    [SerializeField] GameObject bullet;
    Vector3 origin;
    bool taken;

    void Start()
    {
        origin = transform.position;
        if (bruh != null)
            bruh.SetActive(true);
        if (playerbruh != null)
            playerbruh.SetActive(false);
        StarDriftLook.ApplyEnergy(gameObject, new Color(0.55f, 0.75f, 1f));
    }

    public void OnTriggerEnter(Collider other)
    {
        if (taken || other == null || !other.CompareTag("Player"))
            return;
        taken = true;
        if (bruh != null)
            bruh.SetActive(false);
        if (playerbruh != null)
            playerbruh.SetActive(true);
        StarDriftVFX.Pickup(transform.position, new Color(0.5f, 0.8f, 1f));
        AudioBus.Play("pickup", transform.position, 0.5f, 0.7f);
        StarDriftEvents.Say("That's our gun. Left click fires, R reloads.");
    }

    void Update()
    {
        if (taken)
            return;
        transform.Rotate(Vector3.up * speed * Time.deltaTime, Space.Self);
        transform.position = origin + Vector3.up * Mathf.Sin(Time.time * 2f) * 0.15f;
    }
}

public static class StarDriftLook
{
    static Material energy;

    public static void ApplyEnergy(GameObject target, Color tint)
    {
        if (target == null)
            return;
        Shader shader = Shader.Find("StarDrift/EnergyPickup");
        if (shader == null)
            return;
        if (energy == null)
            energy = new Material(shader);
        var renderers = target.GetComponentsInChildren<Renderer>(true);
        for (int i = 0; i < renderers.Length; i++)
        {
            Renderer renderer = renderers[i];
            if (renderer is ParticleSystemRenderer)
                continue;
            Color color = tint;
            Texture tex = null;
            if (renderer.sharedMaterial != null)
            {
                if (renderer.sharedMaterial.HasProperty("_BaseColor"))
                    color = renderer.sharedMaterial.GetColor("_BaseColor");
                if (renderer.sharedMaterial.HasProperty("_BaseMap"))
                    tex = renderer.sharedMaterial.GetTexture("_BaseMap");
            }
            renderer.sharedMaterial = energy;
            var block = new MaterialPropertyBlock();
            renderer.GetPropertyBlock(block);
            block.SetColor("_BaseColor", color.a <= 0f ? tint : color);
            block.SetColor("_EmissionColor", tint);
            if (tex != null)
                block.SetTexture("_BaseMap", tex);
            renderer.SetPropertyBlock(block);
        }
    }
}
