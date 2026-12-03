using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public sealed class FighterHealth : MonoBehaviour
{
    [SerializeField, Min(1)] private int maxHealth = 100;
    [SerializeField] private int currentHealth = 100;

    private double hurtUntil;
    private double lastHitAt = double.NegativeInfinity;

    public int CurrentHealth => currentHealth;
    public bool IsDefeated => currentHealth == 0;
    public bool IsHurt => Time.fixedTimeAsDouble < hurtUntil;
    public bool WasHitThisPhysicsStep => lastHitAt == Time.fixedTimeAsDouble;
    public BoxCollider2D Hurtbox { get; private set; }

    private void Awake()
    {
        Hurtbox = GetComponent<BoxCollider2D>();
        currentHealth = maxHealth;
        hurtUntil = 0;
        lastHitAt = double.NegativeInfinity;
    }

    public void TakeHit(int damage, float hurtDuration)
    {
        if (damage <= 0 || (IsDefeated && !WasHitThisPhysicsStep))
            return;

        currentHealth = Mathf.Max(0, currentHealth - damage);
        hurtUntil = Time.fixedTimeAsDouble + hurtDuration;
        lastHitAt = Time.fixedTimeAsDouble;
    }

    public void ResetForRound()
    {
        currentHealth = maxHealth;
        hurtUntil = 0;
        lastHitAt = double.NegativeInfinity;
    }
}
