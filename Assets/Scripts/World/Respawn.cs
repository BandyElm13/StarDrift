using System.Collections;
using UnityEngine;

public class Respawn : MonoBehaviour
{
    [SerializeField] GameObject playertele;
    [SerializeField] Transform player;
    [SerializeField] Transform destination;
    bool busy;

    void OnTriggerEnter(Collider other)
    {
        if (busy || other == null || !other.CompareTag("Player"))
            return;
        if (player == null)
            player = other.transform;
        StartCoroutine(Warp());
    }

    IEnumerator Warp()
    {
        busy = true;
        AudioBus.Play("portal", transform.position, 0.2f, 0.5f);
        if (playertele != null)
            playertele.SetActive(false);
        yield return new WaitForSeconds(0.12f);
        if (player != null && destination != null)
            player.position = destination.position;
        var gravity = player != null ? player.GetComponent<GravityChange>() : null;
        if (gravity != null)
            gravity.ResetToWorldDown();
        var controller = player != null ? player.GetComponent<PlayerController>() : null;
        if (controller != null)
            controller.SnapLookToGravity();
        if (playertele != null)
            playertele.SetActive(true);
        if (destination != null)
            StarDriftVFX.GravityRing(destination.position, Vector3.up);
        yield return new WaitForSeconds(0.2f);
        busy = false;
    }
}
