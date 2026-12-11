using System.Collections.Generic;
using UnityEngine;

public class CartoonEyes : MonoBehaviour
{
    public bool Angry;

    readonly List<Transform> pupils = new List<Transform>();
    readonly List<Vector3> rest = new List<Vector3>();
    readonly List<Vector3> restScale = new List<Vector3>();
    readonly List<Renderer> eyes = new List<Renderer>();
    float blinkIn;
    float blink;
    MaterialPropertyBlock block;

    void Awake()
    {
        block = new MaterialPropertyBlock();
        var all = GetComponentsInChildren<Transform>(true);
        for (int i = 0; i < all.Length; i++)
        {
            string n = all[i].name.ToLowerInvariant();
            if (!n.Contains("pupil"))
                continue;
            pupils.Add(all[i]);
            rest.Add(all[i].localPosition);
            restScale.Add(all[i].localScale);
        }
        var renderers = GetComponentsInChildren<Renderer>(true);
        for (int i = 0; i < renderers.Length; i++)
        {
            string n = renderers[i].name.ToLowerInvariant();
            if (n.Contains("eye") || n.Contains("pupil"))
                eyes.Add(renderers[i]);
        }
        blinkIn = Random.Range(2f, 5f);
    }

    void LateUpdate()
    {
        Transform player = StarDriftActors.Player;
        blinkIn -= Time.deltaTime;
        if (blinkIn <= 0f)
        {
            blink = 0.12f;
            blinkIn = Random.Range(2.2f, 5.5f);
        }
        if (blink > 0f)
            blink -= Time.deltaTime;

        for (int i = 0; i < pupils.Count; i++)
        {
            Vector3 look = Vector3.zero;
            if (player != null)
            {
                Vector3 dir = pupils[i].InverseTransformDirection((player.position - pupils[i].position).normalized);
                look = Vector3.ClampMagnitude(new Vector3(dir.x, dir.y, 0f), 1f) * 0.03f;
            }
            pupils[i].localPosition = rest[i] + look;
            Vector3 scale = restScale[i];
            if (blink > 0f)
                scale.y *= 0.15f;
            pupils[i].localScale = scale;
        }

        Color glow = Angry ? new Color(1f, 0.2f, 0.25f) : Color.white;
        for (int i = 0; i < eyes.Count; i++)
        {
            eyes[i].GetPropertyBlock(block);
            block.SetColor("_BaseColor", glow);
            block.SetColor("_EmissionColor", Angry ? glow : Color.black);
            eyes[i].SetPropertyBlock(block);
        }
    }
}
