using UnityEngine;

public class OnlyUseInTutorial : MonoBehaviour
{
    private float gravityValue = -4f;
    private Vector3 playerVelocity;

    [SerializeField] private CharacterController characterController;

    void Update()
    {
        if (GetComponent<GravityChange>() != null)
            return;
        if (characterController == null)
            return;
        if (!characterController.isGrounded)
        {
            playerVelocity.y += gravityValue * Time.deltaTime;
        }
        else
        {
            playerVelocity.y = 0f;
        }

        characterController.Move(playerVelocity * Time.deltaTime);
    }
}
