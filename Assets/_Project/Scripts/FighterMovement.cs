using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public sealed class FighterMovement : MonoBehaviour
{
    [SerializeField] private Collider2D ground;
    [SerializeField, Min(0f)] private float moveSpeed = 4.5f;
    [SerializeField, Min(0f)] private float jumpSpeed = 7.4f;
    [SerializeField, Range(0.2f, 1f)] private float crouchHeightRatio = 0.65f;

    private Rigidbody2D body;
    private BoxCollider2D bodyCollider;
    private FighterCombat combat;
    private FighterHealth health;
    private Vector2 standingSize;
    private Vector2 standingOffset;
    private float horizontal;
    private bool jumpRequested;
    private bool crouchHeld;

    public bool IsCrouching { get; private set; }
    public bool IsGrounded => ground != null && body.linearVelocity.y <= 0.05f && bodyCollider.IsTouching(ground);

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        bodyCollider = GetComponent<BoxCollider2D>();
        combat = GetComponent<FighterCombat>();
        health = GetComponent<FighterHealth>();
        standingSize = bodyCollider.size;
        standingOffset = bodyCollider.offset;
    }

    public void SetInput(float horizontal, bool jumpPressed, bool crouchHeld)
    {
        this.horizontal = Mathf.Clamp(horizontal, -1f, 1f);
        this.crouchHeld = crouchHeld;
        // A render frame can finish before the next physics step.
        jumpRequested |= jumpPressed;
    }

    public void ClearInput()
    {
        horizontal = 0f;
        jumpRequested = false;
        crouchHeld = false;
    }

    public void ResetForRound()
    {
        ClearInput();
        SetCrouching(false);
        body.linearVelocity = Vector2.zero;
        body.angularVelocity = 0f;
    }

    private void FixedUpdate()
    {
        var velocity = body.linearVelocity;
        bool onGround = IsGrounded;
        bool locked = (combat != null && combat.IsAttacking) ||
            (health != null && (health.IsHurt || health.IsDefeated));
        bool jump = !locked && onGround && jumpRequested;
        jumpRequested = false;

        SetCrouching(!locked && onGround && crouchHeld && !jump);
        body.linearVelocity = new Vector2(locked ? 0f : horizontal * moveSpeed, jump ? jumpSpeed : velocity.y);
    }

    private void SetCrouching(bool crouching)
    {
        if (IsCrouching == crouching)
            return;

        IsCrouching = crouching;
        float height = crouching ? standingSize.y * crouchHeightRatio : standingSize.y;
        bodyCollider.size = new Vector2(standingSize.x, height);
        // Resize from the bottom so changing pose does not move the feet.
        bodyCollider.offset = new Vector2(standingOffset.x, standingOffset.y + (height - standingSize.y) * 0.5f);
    }
}
