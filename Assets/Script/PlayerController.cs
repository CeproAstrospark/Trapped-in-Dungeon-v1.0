using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{

    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 12f;
    [SerializeField] private float coyoteTime = 0.1f;
    [SerializeField] private float jumpBufferTime = 0.1f;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.15f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private bool spriteFacesRightByDefault = true;
    [SerializeField] private SpriteRenderer spriteRenderer;

    private Animator animator;
    private Rigidbody2D rb;

    private float horizontalInput;
    private bool isGrounded;
    private bool wasGrounded;
    private bool facingRight;

    private float coyoteTimer;
    private float jumpBufferTimer;

    private static readonly int MoveXHash = Animator.StringToHash("MoveX");
    private static readonly int MoveYHash = Animator.StringToHash("MoveY");
    private static readonly int JumpTriggerHash = Animator.StringToHash("jump");
    private static readonly int LandTriggerHash = Animator.StringToHash("land");


    private static readonly int SpeedHash = Animator.StringToHash("Speed");       
    private static readonly int IsGroundedHash = Animator.StringToHash("IsGrounded");
    private static readonly int VelocityYHash = Animator.StringToHash("VelocityY"); 

    private bool hasSpeed, hasIsGrounded, hasVelocityY;
    private bool hasJumpTrigger, hasLandTrigger;

  
    public bool IsFacingRight => facingRight;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();

        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        facingRight = true;
        ApplyFacing();

        foreach (AnimatorControllerParameter p in animator.parameters)
        {
            if (p.nameHash == SpeedHash) hasSpeed = true;
            if (p.nameHash == IsGroundedHash) hasIsGrounded = true;
            if (p.nameHash == VelocityYHash) hasVelocityY = true;
            if (p.nameHash == JumpTriggerHash) hasJumpTrigger = true;
            if (p.nameHash == LandTriggerHash) hasLandTrigger = true;
        }

        if (animator.runtimeAnimatorController == null)
            Debug.LogWarning($"{name}: The Animator has no Controller assigned, so animations won't play.", this);
    }

    private void Update()
    {
        CheckGround();
        HandleMovementInput();
        HandleJumpInput();
        UpdateAnimator();
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(horizontalInput * moveSpeed, rb.linearVelocity.y);
    }

    private void CheckGround()
    {
        if (groundCheck == null)
        {
            isGrounded = false;
            return;
        }

        wasGrounded = isGrounded;
        isGrounded = rb.linearVelocity.y <= 0.01f &&
                     Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        if (isGrounded && !wasGrounded && hasLandTrigger)
            animator.SetTrigger(LandTriggerHash);

        if (isGrounded) coyoteTimer = coyoteTime;
        else coyoteTimer -= Time.deltaTime;
    }

    private void HandleMovementInput()
    {
        horizontalInput = 0f;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) horizontalInput -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) horizontalInput += 1f;
        }

        horizontalInput = Mathf.Clamp(horizontalInput, -1f, 1f);

        if (horizontalInput > 0.01f && !facingRight)
        {
            facingRight = true;
            ApplyFacing();
        }
        else if (horizontalInput < -0.01f && facingRight)
        {
            facingRight = false;
            ApplyFacing();
        }
    }

    private void HandleJumpInput()
    {
        bool jumpPressed = false;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.spaceKey.wasPressedThisFrame)
                jumpPressed = true;
        }

        if (jumpPressed) jumpBufferTimer = jumpBufferTime;
        else jumpBufferTimer -= Time.deltaTime;

        if (jumpBufferTimer > 0f && coyoteTimer > 0f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            if (hasJumpTrigger) animator.SetTrigger(JumpTriggerHash);
            jumpBufferTimer = 0f;
            coyoteTimer = 0f;
        }
    }

    private void UpdateAnimator()
    {
        float moveX = Mathf.Abs(horizontalInput);
        animator.SetFloat(MoveXHash, moveX);
        animator.SetFloat(MoveYHash, 0f);
        if (hasSpeed) animator.SetFloat(SpeedHash, moveX);
        if (hasIsGrounded) animator.SetBool(IsGroundedHash, isGrounded);
        if (hasVelocityY) animator.SetFloat(VelocityYHash, rb.linearVelocity.y);
    }

    private void ApplyFacing()
    {
        if (spriteRenderer == null) return;
        spriteRenderer.flipX = spriteFacesRightByDefault ? !facingRight : facingRight;
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = isGrounded ? Color.green : Color.red;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}