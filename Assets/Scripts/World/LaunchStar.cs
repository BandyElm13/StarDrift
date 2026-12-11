using System.Collections;
using UnityEngine;

public class LaunchStar : MonoBehaviour
{
    [SerializeField] GameObject endObject;
    [SerializeField] float launchTime = 1.5f;
    [SerializeField] float arc = 1.5f;
    [SerializeField] float spinSpeed = 360f;
    [SerializeField] float Speed = 20f;

    bool hasLaunched;

    void Start()
    {
        StarDriftLook.ApplyEnergy(gameObject, StarDriftWidgets.Gold);
    }

    void Update()
    {
        transform.Rotate(Vector3.up, Speed * Time.deltaTime, Space.World);
        transform.Rotate(Vector3.left, Speed * 0.35f * Time.deltaTime, Space.World);
    }

    void OnTriggerEnter(Collider other)
    {
        if (hasLaunched || other == null || !other.CompareTag("Player") || endObject == null)
            return;
        hasLaunched = true;
        StartCoroutine(LaunchPlayer(other.gameObject));
    }

    IEnumerator LaunchPlayer(GameObject player)
    {
        var controller = player.GetComponent<PlayerController>();
        var gravity = player.GetComponent<GravityChange>();
        var body = player.GetComponent<Rigidbody>();
        var character = player.GetComponent<CharacterController>();
        var cam = player.GetComponentInChildren<Camera>();
        float baseFov = cam != null ? cam.fieldOfView : 70f;

        if (controller != null) controller.enabled = false;
        if (gravity != null) gravity.enabled = false;
        if (character != null) character.enabled = false;
        if (body != null) body.isKinematic = true;

        AudioBus.Play("launch", transform.position, 0.2f, 0.8f);
        StarDriftVFX.Pickup(transform.position, StarDriftWidgets.Gold);
        var trail = StarDriftVFX.Follow(player.transform, StarDriftWidgets.Gold, 0.08f, 30f);
        yield return new WaitForSeconds(0.28f);

        Vector3 up = gravity != null ? -gravity.GravityDir : Vector3.up;
        Vector3 start = player.transform.position;
        Vector3 end = endObject.transform.position;
        float elapsed = 0f;
        while (elapsed < launchTime)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / launchTime);
            Vector3 line = Vector3.Lerp(start, end, t);
            float height = Mathf.Sin(t * Mathf.PI) * arc;
            player.transform.position = line + up * height;
            player.transform.Rotate(up, spinSpeed * Time.deltaTime, Space.World);
            if (cam != null)
                cam.fieldOfView = baseFov + Mathf.Sin(t * Mathf.PI) * 16f;
            yield return null;
        }

        player.transform.position = end;
        if (controller != null)
            controller.SnapLookToGravity();
        if (cam != null)
            cam.fieldOfView = baseFov;
        if (trail != null)
            Destroy(trail.gameObject);
        if (character != null) character.enabled = true;
        if (gravity != null) gravity.enabled = true;
        if (controller != null) controller.enabled = true;
        if (body != null) body.isKinematic = false;
        CameraFeel.AddShake(0.4f);
        AudioBus.Play("land", end, 0.3f, 0.6f);
        StarDriftVFX.GravityRing(end, up);
        hasLaunched = false;
    }
}
