using UnityEngine;

[DefaultExecutionOrder(-20)]
public class GravityChange : MonoBehaviour
{
    public float gravityStrength = 25f;
    public float rotationSpeed = 6f;
    public float jumpForce = 6f;
    public Vector3 GravityDir => gravityDir;
    public Quaternion GravityTilt => gravityTilt;
    public bool IsGrounded { get; private set; }
    public bool IsAimingGravity => aiming;
    public float RollHint { get; private set; }
    public Vector3 PreviewDirection { get; private set; }

    [SerializeField] float coyoteTime = 0.12f;
    [SerializeField] float jumpBuffer = 0.12f;
    [SerializeField] float shiftCooldown = 0.55f;
    [SerializeField] float shiftDuration = 0.42f;

    CharacterController controller;
    Camera playerCamera;
    Vector3 gravityDir = Vector3.down;
    float gravityVelocity;
    Quaternion gravityTilt = Quaternion.identity;
    Quaternion targetTilt = Quaternion.identity;
    Quaternion shiftFrom = Quaternion.identity;
    float shiftT = 1f;
    float shiftSign = 1f;
    float cooldown;
    float lastGrounded = -10f;
    float lastJumpPressed = -10f;
    bool jumpHeld;
    bool cutJump;
    bool aiming;
    LineRenderer preview;
    Renderer highlighted;
    MaterialPropertyBlock highlightBlock;
    float pulse;

    static readonly Vector3[] Cardinals =
    {
        Vector3.forward, Vector3.back, Vector3.left, Vector3.right, Vector3.up, Vector3.down
    };

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        // The tutorial turns the Rigidbody's gravity on. A moving Rigidbody and a
        // CharacterController on the same object cancel each other, so the player
        // never falls. The controller applies gravity itself.
        Rigidbody body = GetComponent<Rigidbody>();
        if (body != null)
        {
            body.isKinematic = true;
            body.useGravity = false;
        }
        playerCamera = GetComponentInChildren<Camera>();
        if (playerCamera == null)
            playerCamera = Camera.main;
        gravityDir = Vector3.down;
        gravityTilt = Quaternion.identity;
        targetTilt = Quaternion.identity;
        highlightBlock = new MaterialPropertyBlock();
    }

    void Update()
    {
        if (PauseMenu.IsOpen)
            return;
        cooldown -= Time.deltaTime;
        HandleGravityInput();
        SmoothRotateToGravity();
        ApplyGravity();
        pulse = Mathf.MoveTowards(pulse, 0f, Time.deltaTime * 1.35f);
        Shader.SetGlobalVector("_GravityDir", gravityDir);
        Shader.SetGlobalFloat("_GravityShiftPulse", pulse);
        Shader.SetGlobalFloat("_WarpChromatic", pulse);
    }

    public void SetGravity(Vector3 direction)
    {
        if (direction.sqrMagnitude < 0.01f)
            return;
        Vector3 next = direction.normalized;
        if (Vector3.Angle(next, gravityDir) < 2f)
            return;
        Vector3 oldUp = -gravityDir;
        gravityDir = next;
        gravityVelocity = 0f;
        Vector3 newUp = -gravityDir;
        Vector3 forward = Vector3.ProjectOnPlane(playerCamera != null ? playerCamera.transform.forward : Vector3.forward, newUp);
        if (forward.sqrMagnitude < 0.0001f)
            forward = Vector3.ProjectOnPlane(Vector3.forward, newUp);
        if (forward.sqrMagnitude < 0.0001f)
            forward = Vector3.ProjectOnPlane(Vector3.right, newUp);
        targetTilt = Quaternion.LookRotation(forward.normalized, newUp);
        shiftFrom = gravityTilt;
        shiftT = 0f;
        Vector3 axis = Vector3.Cross(oldUp, newUp);
        Vector3 view = playerCamera != null ? playerCamera.transform.forward : transform.forward;
        shiftSign = Vector3.Dot(axis, view) >= 0f ? 1f : -1f;
        pulse = 1f;
        cooldown = shiftCooldown;
        CameraFeel.AddShake(0.55f);
        CameraFeel.AddFov(8f);
        AudioBus.Play("gravity", transform.position, 0.2f, 0.9f);
        StarDriftVFX.GravityRing(transform.position + gravityDir * (controller != null ? controller.height * 0.45f : 0.8f), newUp);
        StarDriftEvents.RaiseGravity();
        if (!SaveGame.Data.firstGravity)
        {
            SaveGame.Data.firstGravity = true;
            SaveGame.Write();
            StarDriftEvents.Say("The world just turned. Hold Right Mouse and tap E while looking where you want down to be.");
        }
    }

    public void ResetToWorldDown()
    {
        SetGravity(Vector3.down);
    }

    void HandleGravityInput()
    {
        aiming = StarDriftInput.GravityAimHeld;
        PreviewDirection = ChooseCardinal();
        UpdatePreview();
        if (!aiming || !StarDriftInput.GravityShiftPressed || cooldown > 0f)
            return;
        SetGravity(PreviewDirection);
    }

    Vector3 ChooseCardinal()
    {
        Vector3 cameraDirection = playerCamera != null ? playerCamera.transform.forward : transform.forward;
        Vector3 best = Vector3.down;
        float bestDot = -Mathf.Infinity;
        for (int i = 0; i < Cardinals.Length; i++)
        {
            float dot = Vector3.Dot(cameraDirection, Cardinals[i]);
            if (dot > bestDot)
            {
                bestDot = dot;
                best = Cardinals[i];
            }
        }
        return best;
    }

    void UpdatePreview()
    {
        if (!aiming)
        {
            if (preview != null)
                preview.enabled = false;
            ClearHighlight();
            return;
        }

        if (preview == null)
        {
            var go = new GameObject("Gravity Preview");
            go.transform.SetParent(transform, false);
            preview = go.AddComponent<LineRenderer>();
            preview.positionCount = 2;
            preview.startWidth = 0.06f;
            preview.endWidth = 0.16f;
            preview.material = new Material(Shader.Find("Sprites/Default"));
            preview.numCapVertices = 4;
            preview.useWorldSpace = true;
        }
        preview.enabled = true;
        preview.startColor = StarDriftWidgets.Violet;
        preview.endColor = StarDriftWidgets.Aqua;
        Vector3 origin = transform.position;
        preview.SetPosition(0, origin);
        preview.SetPosition(1, origin + PreviewDirection * 2.4f);

        ClearHighlight();
        if (playerCamera == null)
            return;
        if (Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out RaycastHit hit, 40f, ~0, QueryTriggerInteraction.Ignore))
        {
            highlighted = hit.collider.GetComponent<Renderer>();
            if (highlighted == null)
                highlighted = hit.collider.GetComponentInParent<Renderer>();
            if (highlighted != null)
            {
                highlighted.GetPropertyBlock(highlightBlock);
                highlightBlock.SetColor("_EmissionColor", new Color(0.45f, 0.3f, 1f));
                highlightBlock.SetFloat("_FloorGlow", 1.4f);
                highlighted.SetPropertyBlock(highlightBlock);
            }
        }
    }

    void ClearHighlight()
    {
        if (highlighted == null)
            return;
        highlighted.SetPropertyBlock(null);
        highlighted = null;
    }

    void SmoothRotateToGravity()
    {
        if (shiftT >= 1f)
        {
            gravityTilt = targetTilt;
            RollHint = Mathf.Lerp(RollHint, 0f, Time.deltaTime * 6f);
            return;
        }
        float duration = shiftDuration;
        if (rotationSpeed > 0.1f)
            duration = Mathf.Clamp(6f / rotationSpeed, 0.28f, 0.7f);
        shiftT = Mathf.Clamp01(shiftT + Time.deltaTime / duration);
        float eased = Mathf.SmoothStep(0f, 1f, shiftT);
        gravityTilt = Quaternion.Slerp(shiftFrom, targetTilt, eased);
        RollHint = Mathf.Sin(shiftT * Mathf.PI) * 16f * shiftSign;
    }

    void ApplyGravity()
    {
        if (controller == null)
            return;

        IsGrounded = IsGroundedCustom();
        if (IsGrounded)
            lastGrounded = Time.time;
        if (StarDriftInput.JumpPressed)
            lastJumpPressed = Time.time;
        jumpHeld = StarDriftInput.JumpHeld;

        bool canJump = Time.time - lastGrounded <= coyoteTime;
        bool buffered = Time.time - lastJumpPressed <= jumpBuffer;
        if (canJump && buffered)
        {
            gravityVelocity = -jumpForce;
            lastJumpPressed = -10f;
            lastGrounded = -10f;
            cutJump = false;
            AudioBus.Play("jump", transform.position, 0.15f, 0.55f);
        }
        else if (!jumpHeld && gravityVelocity < 0f && !cutJump)
        {
            gravityVelocity *= 0.45f;
            cutJump = true;
        }

        if (IsGrounded && gravityVelocity >= 0f)
            gravityVelocity = 2f;

        if (!IsGrounded)
            gravityVelocity += gravityStrength * Time.deltaTime;

        controller.Move(gravityDir * gravityVelocity * Time.deltaTime);

        if (IsGrounded && gravityVelocity > 0f && !wasGrounded)
            AudioBus.Play("land", transform.position, 0.2f, 0.35f);
        wasGrounded = IsGrounded;
    }

    bool wasGrounded = true;

    bool IsGroundedCustom()
    {
        if (controller == null)
            return false;
        Vector3 origin = transform.TransformPoint(controller.center);
        float distance = controller.height * 0.5f + controller.skinWidth + 0.12f;
        RaycastHit[] hits = Physics.RaycastAll(origin, gravityDir, distance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < hits.Length; i++)
        {
            Transform hit = hits[i].collider.transform;
            if (hit == transform || hit.IsChildOf(transform))
                continue;
            return true;
        }
        return false;
    }
}
