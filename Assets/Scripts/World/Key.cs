using System.Collections;
using UnityEngine;

public class Key : MonoBehaviour
{
    [SerializeField] GameObject OpenDoor;
    [SerializeField] GameObject CloseDoor;
    [SerializeField] GameObject key;
    bool taken;

    void Start()
    {
        StarDriftLook.ApplyEnergy(gameObject, new Color(0.95f, 0.85f, 0.35f));
    }

    void OnTriggerEnter(Collider other)
    {
        if (taken || other == null || !other.CompareTag("Player"))
            return;
        taken = true;
        StartCoroutine(Open());
    }

    IEnumerator Open()
    {
        StarDriftVFX.Pickup(transform.position, StarDriftWidgets.Gold);
        AudioBus.Play("key", transform.position, 0.6f, 0.75f);
        StarDriftEvents.Say("A key. That door won't stay shut.");
        if (key != null)
            key.SetActive(false);

        if (CloseDoor != null)
        {
            Vector3 start = CloseDoor.transform.position;
            Vector3 end = start + CloseDoor.transform.right * 2.2f;
            float t = 0f;
            while (t < 0.45f)
            {
                t += Time.deltaTime;
                CloseDoor.transform.position = Vector3.Lerp(start, end, t / 0.45f);
                yield return null;
            }
            CloseDoor.SetActive(false);
        }
        if (OpenDoor != null)
        {
            OpenDoor.SetActive(true);
            Vector3 scale = OpenDoor.transform.localScale;
            OpenDoor.transform.localScale = scale * 0.9f;
            float t = 0f;
            while (t < 0.2f)
            {
                t += Time.deltaTime;
                OpenDoor.transform.localScale = Vector3.Lerp(scale * 0.9f, scale, t / 0.2f);
                yield return null;
            }
        }
        AudioBus.Play("door", transform.position, 0.5f, 0.6f);
    }

    void Update()
    {
        if (!taken)
            transform.Rotate(Vector3.up * 90f * Time.deltaTime, Space.Self);
    }
}
