using UnityEngine;

public class DeathDoor : MonoBehaviour
{
    void Start()
    {
        var renderers = GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0)
        {
            var box = GetComponent<BoxCollider>();
            var visual = GameObject.CreatePrimitive(PrimitiveType.Cube);
            visual.name = "Hazard Glow";
            visual.transform.SetParent(transform, false);
            if (box != null)
            {
                visual.transform.localPosition = box.center;
                visual.transform.localScale = box.size;
            }
            var extra = visual.GetComponent<Collider>();
            if (extra != null)
                Destroy(extra);
            renderers = visual.GetComponentsInChildren<Renderer>();
        }
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] == null || renderers[i].sharedMaterial == null)
                continue;
            renderers[i].material.color = new Color(0.85f, 0.12f, 0.18f, 0.55f);
            if (renderers[i].material.HasProperty("_EmissionColor"))
                renderers[i].material.SetColor("_EmissionColor", new Color(1f, 0.15f, 0.2f));
            if (renderers[i].material.HasProperty("_BaseColor"))
                renderers[i].material.SetColor("_BaseColor", new Color(0.7f, 0.08f, 0.12f, 0.8f));
        }
        StarDriftVFX.Follow(transform, new Color(1f, 0.25f, 0.3f, 0.8f), 0.08f, 10f);
        AudioBus.Play("heart", transform.position, 1f, 0.15f);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other == null || !other.CompareTag("Player"))
            return;
        var player = other.GetComponent<PlayerStats>();
        if (player == null)
            player = other.GetComponentInParent<PlayerStats>();
        if (player == null)
            return;
        CameraFeel.AddShake(0.7f);
        AudioBus.Play("hurt", transform.position, 0.4f, 0.8f);
        player.takeDamage(100000f, transform.position, "Hazard");
    }
}
