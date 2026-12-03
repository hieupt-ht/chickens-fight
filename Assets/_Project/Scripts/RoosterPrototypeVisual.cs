using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public sealed class RoosterPrototypeVisual : MonoBehaviour
{
    [SerializeField] private Transform opponent;
    [SerializeField] private Sprite crouchingSprite;

    private SpriteRenderer spriteRenderer;
    private FighterMovement movement;
    private FighterCombat combat;
    private FighterHealth health;
    private Sprite standingSprite;
    private Color standingColor;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        movement = GetComponentInParent<FighterMovement>();
        combat = GetComponentInParent<FighterCombat>();
        health = GetComponentInParent<FighterHealth>();
        standingSprite = spriteRenderer.sprite;
        standingColor = spriteRenderer.color;
    }

    private void LateUpdate()
    {
        var pose = movement != null && movement.IsCrouching && crouchingSprite != null
            ? crouchingSprite
            : standingSprite;
        if (spriteRenderer.sprite != pose)
            spriteRenderer.sprite = pose;

        spriteRenderer.color = health != null && health.IsHurt
            ? Color.Lerp(standingColor, Color.red, 0.65f)
            : standingColor;

        if (combat != null && combat.IsAttacking)
            spriteRenderer.flipX = combat.FacingDirection < 0;
        else if (opponent != null)
        {
            float distance = opponent.position.x - transform.position.x;
            if (Mathf.Abs(distance) > 0.01f)
                spriteRenderer.flipX = distance < 0f;
        }
    }
}
