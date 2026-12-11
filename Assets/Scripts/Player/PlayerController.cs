using UnityEngine;

[DefaultExecutionOrder(10)]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private CharacterController characterController;
    [SerializeField] private new Camera camera;
    [SerializeField] private float speed = 4f;
    [SerializeField] private float sprint = 1.2f;
    [SerializeField] private string level;

    [SerializeField] float groundAcceleration = 28f;
    [SerializeField] float airAcceleration = 8f;
    [SerializeField] float bobAmount = 0.035f;

    float xRotation;
    float yRotation;
    float bobPhase;
    float stepTimer;
    float baseFov = 70f;
    Vector3 planarVelocity;
    Vector3 cameraOrigin;
    GravityChange gravityChange;
    bool sprinting;

    public bool IsSprinting => sprinting;

    void Start()
    {
        if (characterController == null)
            characterController = GetComponent<CharacterController>();
        if (camera == null)
            camera = GetComponentInChildren<Camera>();
        gravityChange = GetComponent<GravityChange>();
        if (camera != null)
        {
            cameraOrigin = camera.transform.localPosition;
            baseFov = camera.fieldOfView > 1f ? camera.fieldOfView : SaveGame.Data.fov;
        }
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        if (StarDriftInput.PausePressed)
            PauseMenu.Toggle();
        if (StarDriftInput.HubPressed && !PauseMenu.IsOpen)
            SceneFade.Load("StarDriftHub");
        if (PauseMenu.IsOpen || camera == null || characterController == null)
            return;

        HandleMouseLook();
        HandleMovement();
        ApplyCameraFeel();
    }

    public void SnapLookToGravity()
    {
        if (gravityChange == null)
            gravityChange = GetComponent<GravityChange>();
        transform.rotation = gravityChange != null
            ? gravityChange.GravityTilt * Quaternion.Euler(0f, xRotation, 0f)
            : Quaternion.Euler(0f, xRotation, 0f);
        if (camera != null)
            camera.transform.localRotation = Quaternion.Euler(yRotation, 0f, 0f);
    }

    public void AddImpulse(Vector3 worldVelocity)
    {
        planarVelocity += worldVelocity;
    }

    void HandleMouseLook()
    {
        Vector2 look = StarDriftInput.Look;
        float sens = 0.055f * Mathf.Max(0.05f, SaveGame.Data.sensitivity);
        yRotation -= look.y * sens;
        yRotation = Mathf.Clamp(yRotation, -90f, 90f);
        xRotation += look.x * sens;

        Quaternion tilt = gravityChange != null ? gravityChange.GravityTilt : Quaternion.identity;
        transform.rotation = tilt * Quaternion.Euler(0f, xRotation, 0f);

        float roll = gravityChange != null ? gravityChange.RollHint : 0f;
        roll += CameraFeel.Roll;
        float recoil = CameraFeel.Recoil;
        camera.transform.localRotation = Quaternion.Euler(yRotation - recoil, 0f, roll);
    }

    void HandleMovement()
    {
        Vector3 up = gravityChange != null ? -gravityChange.GravityDir : Vector3.up;
        Transform view = camera.transform;
        Vector3 forward = Vector3.ProjectOnPlane(view.forward, up);
        Vector3 right = Vector3.ProjectOnPlane(view.right, up);
        if (forward.sqrMagnitude < 0.0001f)
            forward = Vector3.ProjectOnPlane(transform.forward, up);
        forward.Normalize();
        right.Normalize();

        Vector2 move = StarDriftInput.Move;
        Vector3 wish = forward * move.y + right * move.x;
        if (wish.sqrMagnitude > 1f)
            wish.Normalize();

        bool grounded = gravityChange == null || gravityChange.IsGrounded;
        sprinting = StarDriftInput.SprintHeld && wish.sqrMagnitude > 0.05f && grounded;
        float targetSpeed = sprinting ? speed * sprint : speed;
        float accel = grounded ? groundAcceleration : airAcceleration;
        planarVelocity = Vector3.MoveTowards(planarVelocity, wish * targetSpeed, accel * Time.deltaTime);
        planarVelocity = Vector3.ProjectOnPlane(planarVelocity, up);
        characterController.Move(planarVelocity * Time.deltaTime);

        Shader.SetGlobalFloat("_SpeedStretch", sprinting || CameraFeel.FovKick > 8f ? 1f : 0f);

        if (grounded && planarVelocity.magnitude > 0.6f)
        {
            stepTimer -= Time.deltaTime;
            if (stepTimer <= 0f)
            {
                AudioBus.PlayFootstep(transform.position);
                stepTimer = sprinting ? 0.28f : 0.46f;
            }
        }
    }

    void ApplyCameraFeel()
    {
        CameraFeel.Decay();
        float dt = Time.deltaTime;
        bool grounded = gravityChange == null || gravityChange.IsGrounded;
        Vector3 bob = Vector3.zero;
        if (grounded && planarVelocity.magnitude > 0.5f)
        {
            bobPhase += dt * (sprinting ? 13f : 9f);
            bob = new Vector3(Mathf.Sin(bobPhase) * bobAmount, Mathf.Abs(Mathf.Cos(bobPhase)) * bobAmount, 0f);
        }
        else
        {
            bobPhase = 0f;
        }

        Vector3 shake = Vector3.zero;
        if (CameraFeel.Shake > 0.01f)
            shake = Random.insideUnitSphere * CameraFeel.Shake * 0.05f;
        camera.transform.localPosition = cameraOrigin + bob + shake;

        float targetFov = (SaveGame.Data.fov > 40f ? SaveGame.Data.fov : baseFov) + (sprinting ? 6f : 0f) + CameraFeel.FovKick;
        camera.fieldOfView = Mathf.Lerp(camera.fieldOfView, targetFov, dt * 8f);
    }
}
