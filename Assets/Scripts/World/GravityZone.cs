using UnityEngine;

public class GravityZone : MonoBehaviour
{
    public Vector3 direction = Vector3.up;

    void OnTriggerEnter(Collider other)
    {
        if (other == null || !other.CompareTag("Player"))
            return;
        var gravity = other.GetComponent<GravityChange>();
        if (gravity != null)
            gravity.SetGravity(direction);
    }
}