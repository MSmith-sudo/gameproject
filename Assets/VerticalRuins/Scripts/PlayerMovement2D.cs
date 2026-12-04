using System;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// Put this on the Player, alongside a Rigidbody2D and BoxCollider2D.
namespace BuriedShardsPlatformer
{
[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class PlayerMovement2D : MonoBehaviour
{
    [Header("Movement (world units per second)")]
    [SerializeField] private float walkSpeed = 5f;
    [SerializeField] private float runSpeed = 8f;
    [SerializeField] private float crouchSpeed = 2.5f;
    [SerializeField] private float acceleration = 45f;
    [SerializeField] private float braking = 60f;
    [SerializeField] private float jumpSpeed = 12f;

    [Header("Charged crouch jump")]
    [SerializeField, Min(0.05f)] private float chargeTime = 0.8f;
    [SerializeField] private float highJumpSpeed = 17f;

    [Header("Slide and roll")]
    [SerializeField] private float slideStartSpeed = 10f;
    [SerializeField] private float slideMinimumSpeed = 6f;
    [SerializeField] private float slideBraking = 12f;
    [SerializeField, Min(0.02f)] private float slideDuration = 0.65f;
    [SerializeField] private float rollSpeed = 9f;
    [SerializeField, Min(0.02f)] private float rollDuration = 0.4f;
    [SerializeField, Min(0f)] private float actionCooldown = 0.3f;

    [Header("Collision")]
    [Tooltip("Select the Ground layer. Keep the Player on a different layer.")]
    [SerializeField] private LayerMask groundLayers;
    [SerializeField, Range(0.3f, 0.9f)] private float crouchHeight = 0.55f;
    [SerializeField] private float groundProbeDistance = 0.06f;

    [Header("Optional child containing your sprite")]
    [SerializeField] private Transform visual;

    [field: SerializeField] public bool IsGrounded { get; private set; }
    [field: SerializeField] public bool IsCrouching { get; private set; }
    [field: SerializeField] public bool IsLookingUp { get; private set; }
    [field: SerializeField] public bool IsRunning { get; private set; }
    [field: SerializeField] public bool IsSliding { get; private set; }
    [field: SerializeField] public bool IsRolling { get; private set; }
    public bool IsHighJumpReady => chargeElapsed >= chargeTime;
    public float ChargeProgress => Mathf.Clamp01(chargeElapsed / chargeTime);
    public bool InputBlocked { get; set; }
    public event Action<bool> Jumped;
    public event Action RollStarted;
    private float jumpMultiplier = 1, rollMultiplier = 1;
    public void SetProgressMultipliers(float jump, float roll) { jumpMultiplier = Mathf.Clamp(jump, 1, 1.35f); rollMultiplier = Mathf.Clamp(roll, 1, 2f); }
    public void ApplyImpulse(Vector2 impulse) { ClearInput(); EndAction(); cooldownRemaining = actionCooldown; Velocity = impulse; IsGrounded = false; }

    public void Configure(LayerMask collisionLayers)
    {
        groundLayers = collisionLayers;
        walkSpeed = RuinsLayout.WalkSpeed; runSpeed = RuinsLayout.RunSpeed;
        jumpSpeed = RuinsLayout.JumpSpeed; highJumpSpeed = RuinsLayout.HighJumpSpeed;
        crouchHeight = RuinsLayout.CrouchRatio;
    }

    public void Respawn(Vector2 centre)
    {
        ClearInput(); EndAction(); cooldownRemaining = 0;
        SetCrouch(false); IsGrounded = IsLookingUp = IsRunning = false;
        body.position = centre; Velocity = Vector2.zero; body.angularVelocity = 0;
    }

    private Rigidbody2D body;
    private BoxCollider2D hitbox;
    private Vector2 standingSize, standingOffset;
    private Vector3 visualScale, visualPosition;
    private float moveInput;
    private bool runHeld, crouchHeld, lookHeld, jumpQueued;
    private bool crouchQueued, rollQueued;
    private float chargeElapsed, actionRemaining, cooldownRemaining;
    private float actionDirection = 1f;
    private float facingDirection = 1f;

    // One place to handle the API name change between Unity versions.
    private Vector2 Velocity
    {
#if UNITY_6000_0_OR_NEWER
        get => body.linearVelocity;
        set => body.linearVelocity = value;
#else
        get => body.velocity;
        set => body.velocity = value;
#endif
    }

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        hitbox = GetComponent<BoxCollider2D>();
        standingSize = hitbox.size;
        standingOffset = hitbox.offset;
        if (visual != null && visual != transform)
        {
            visualScale = visual.localScale;
            visualPosition = visual.localPosition;
        }
        else visual = null;
    }

    // Read keys every rendered frame so short presses aren't missed.
    private void Update()
    {
        if (InputBlocked) { ClearInput(); return; }
#if ENABLE_INPUT_SYSTEM
        var keyboard = Keyboard.current;
        if (keyboard == null) { ClearInput(); return; }
        moveInput = (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed ? 1 : 0)
                  - (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed ? 1 : 0);
        runHeld = keyboard.leftShiftKey.isPressed || keyboard.rightShiftKey.isPressed;
        bool nextCrouch = keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed;
        crouchQueued |= nextCrouch && !crouchHeld;
        crouchHeld = nextCrouch;
        lookHeld = keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed;
        jumpQueued |= keyboard.spaceKey.wasPressedThisFrame;
        rollQueued |= keyboard.eKey.wasPressedThisFrame;
#elif ENABLE_LEGACY_INPUT_MANAGER
        moveInput = (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow) ? 1 : 0)
                  - (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow) ? 1 : 0);
        runHeld = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
        bool nextCrouch = Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow);
        crouchQueued |= nextCrouch && !crouchHeld;
        crouchHeld = nextCrouch;
        lookHeld = Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow);
        jumpQueued |= Input.GetKeyDown(KeyCode.Space);
        rollQueued |= Input.GetKeyDown(KeyCode.E);
#else
        ClearInput();
#endif
    }

    // Change the physics body's motion on Unity's physics clock.
    private void FixedUpdate()
    {
        if (InputBlocked)
        {
            ClearInput();
            if (body.simulated) Velocity = new Vector2(0, Velocity.y);
            return;
        }
        Bounds bounds = hitbox.bounds;
        Vector2 feet = new Vector2(bounds.center.x, bounds.min.y);
        RaycastHit2D ground = Physics2D.BoxCast(
            feet + Vector2.up * 0.02f,
            new Vector2(bounds.size.x * 0.85f, 0.02f), 0f,
            Vector2.down, groundProbeDistance, groundLayers);
        IsGrounded = ground.collider != null && ground.normal.y > 0.5f && Velocity.y <= 0.1f;

        float dt = Time.fixedDeltaTime;
        cooldownRemaining = Mathf.Max(0f, cooldownRemaining - dt);
        if (moveInput != 0f) facingDirection = Mathf.Sign(moveInput);
        Vector2 velocity = Velocity;

        // A timed action owns horizontal movement so walking cannot overwrite it.
        if (IsSliding || IsRolling)
        {
            actionRemaining -= dt;
            if (!IsGrounded || actionRemaining <= 0f ||
                (IsSliding && Mathf.Abs(velocity.x) < 0.5f)) EndAction();
        }

        if (!IsSliding && !IsRolling && IsGrounded && cooldownRemaining <= 0f)
        {
            // Roll wins when both action inputs arrive on the same physics step.
            if (rollQueued) StartAction(false, ref velocity);
            else if (crouchQueued && runHeld && moveInput != 0f &&
                Mathf.Abs(velocity.x) >= slideMinimumSpeed &&
                Mathf.Sign(velocity.x) == Mathf.Sign(moveInput)) StartAction(true, ref velocity);
        }

        if (IsSliding || IsRolling)
        {
            SetCrouch(true);
            chargeElapsed = 0f;
            IsRunning = IsLookingUp = false;
            velocity.x = IsRolling ? actionDirection * rollSpeed :
                Mathf.MoveTowards(velocity.x, 0f, slideBraking * dt);
            Velocity = velocity;
            ConsumePresses();
            return;
        }

        // Only deliberate, grounded crouching charges; a slide or roll never does.
        if (crouchHeld && IsGrounded) chargeElapsed += dt;
        else chargeElapsed = 0f;

        // Stay crouched under a ceiling, even after the key is released.
        bool wantsCrouch = crouchHeld && IsGrounded;
        if (IsCrouching && !wantsCrouch && !CanStand()) wantsCrouch = true;
        SetCrouch(wantsCrouch);
        IsLookingUp = lookHeld && !IsCrouching;
        IsRunning = runHeld && !IsCrouching && Mathf.Abs(moveInput) > 0f;

        float speed = IsCrouching ? crouchSpeed : (IsRunning ? runSpeed : walkSpeed);
        float rate = moveInput == 0f ? braking : acceleration;
        velocity.x = Mathf.MoveTowards(velocity.x, moveInput * speed, rate * Time.fixedDeltaTime);
        if (jumpQueued && IsGrounded && (!IsCrouching || CanStand()))
        {
            // Space also jumps out of crouch; a full charge selects the higher jump.
            bool charged = IsHighJumpReady;
            velocity.y = (charged ? highJumpSpeed : jumpSpeed) * jumpMultiplier;
            Jumped?.Invoke(charged);
            SetCrouch(false);
            chargeElapsed = 0f;
            IsLookingUp = false;
            IsGrounded = false;
        }
        ConsumePresses(); // Holding a key doesn't repeatedly trigger an action.
        Velocity = velocity;
    }

    private void StartAction(bool slide, ref Vector2 velocity)
    {
        IsSliding = slide;
        IsRolling = !slide;
        actionDirection = slide ? Mathf.Sign(velocity.x) : facingDirection;
        actionRemaining = slide ? slideDuration : rollDuration * rollMultiplier;
        if (!slide) RollStarted?.Invoke();
        velocity.x = actionDirection * (slide ? slideStartSpeed : rollSpeed);
        chargeElapsed = 0f;
    }

    private void EndAction()
    {
        IsSliding = IsRolling = false;
        cooldownRemaining = actionCooldown;
    }

    private void ConsumePresses()
    {
        jumpQueued = crouchQueued = rollQueued = false;
    }

    private bool CanStand()
    {
        // Check only the extra space above the crouched head, avoiding the floor.
        float extraHeight = standingSize.y - hitbox.size.y;
        Vector2 localCenter = standingOffset + Vector2.up * (standingSize.y * 0.5f - extraHeight * 0.5f);
        Vector2 worldSize = Vector2.Scale(new Vector2(standingSize.x * 0.95f, extraHeight),
            new Vector2(Mathf.Abs(transform.lossyScale.x), Mathf.Abs(transform.lossyScale.y)));
        return Physics2D.OverlapBox(transform.TransformPoint(localCenter), worldSize, 0f, groundLayers) == null;
    }

    private void SetCrouch(bool crouch)
    {
        IsCrouching = crouch;
        float height = crouch ? crouchHeight : 1f;
        hitbox.size = new Vector2(standingSize.x, standingSize.y * height);
        // Lower the center as we shrink so the feet stay in place.
        float drop = standingSize.y * (1f - height) * 0.5f;
        hitbox.offset = standingOffset + Vector2.down * drop;
        if (visual != null)
        {
            visual.localScale = new Vector3(visualScale.x, visualScale.y * height, visualScale.z);
            visual.localPosition = visualPosition + Vector3.down * drop;
        }
    }

    private void ClearInput()
    {
        moveInput = 0f;
        runHeld = crouchHeld = lookHeld = false;
        ConsumePresses();
        chargeElapsed = 0f;
    }

    private void OnApplicationFocus(bool focused)
    {
        if (!focused) ClearInput();
    }

    private void OnDisable()
    {
        ClearInput();
        EndAction();
    }
}
}
