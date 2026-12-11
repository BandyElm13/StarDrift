using System.Collections;
using UnityEngine;

public class SpawnPlatform : MonoBehaviour
{
    [SerializeField] GameObject platform;
    [SerializeField] bool timedPattern;
    [SerializeField] float visibleTime = 2.2f;
    [SerializeField] float hiddenTime = 1.4f;

    Vector3 shownScale = Vector3.one;
    bool playerInside;
    Renderer[] renderers;
    MaterialPropertyBlock block;

    void Start()
    {
        if (platform == null)
            return;
        shownScale = platform.transform.localScale;
        renderers = platform.GetComponentsInChildren<Renderer>(true);
        block = new MaterialPropertyBlock();
        platform.SetActive(false);
        string n = gameObject.name.ToLowerInvariant();
        if (n.Contains("sequence") || n.Contains("timed"))
            timedPattern = true;
        if (timedPattern)
            StartCoroutine(Cycle());
    }

    void OnTriggerEnter(Collider other)
    {
        if (timedPattern || other == null || !other.CompareTag("Player"))
            return;
        playerInside = true;
        StopAllCoroutines();
        StartCoroutine(Present(true));
    }

    void OnTriggerExit(Collider other)
    {
        if (timedPattern || other == null || !other.CompareTag("Player"))
            return;
        playerInside = false;
        StartCoroutine(HideSoon());
    }

    IEnumerator HideSoon()
    {
        yield return new WaitForSeconds(0.05f);
        if (!playerInside)
            yield return Present(false);
    }

    IEnumerator Cycle()
    {
        while (true)
        {
            yield return Present(true);
            yield return new WaitForSeconds(visibleTime);
            yield return Present(false);
            yield return new WaitForSeconds(hiddenTime);
        }
    }

    IEnumerator Present(bool show)
    {
        if (platform == null)
            yield break;
        if (show)
        {
            platform.SetActive(true);
            platform.transform.localScale = shownScale * 0.82f;
            Paint(1f);
            AudioBus.Play("portal", platform.transform.position, 0.9f, 0.35f);
            float t = 0f;
            while (t < 0.18f)
            {
                t += Time.deltaTime;
                float k = t / 0.18f;
                platform.transform.localScale = Vector3.Lerp(shownScale * 0.82f, shownScale, k);
                Paint(1f - k);
                yield return null;
            }
            platform.transform.localScale = shownScale;
            Paint(0f);
        }
        else
        {
            Paint(0.8f);
            yield return new WaitForSeconds(0.08f);
            platform.SetActive(false);
        }
    }

    void Paint(float hologram)
    {
        if (renderers == null)
            return;
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] == null)
                continue;
            renderers[i].GetPropertyBlock(block);
            block.SetFloat("_Hologram", hologram);
            renderers[i].SetPropertyBlock(block);
        }
    }
}
