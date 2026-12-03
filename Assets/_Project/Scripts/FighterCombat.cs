using System;
using UnityEngine;

[DefaultExecutionOrder(-100)]
[RequireComponent(typeof(FighterMovement), typeof(FighterHealth))]
public sealed class FighterCombat : MonoBehaviour
{
    public enum Attack { None, Peck, Kick }
    public enum AttackPhase { Idle, Startup, Active, Recovery }

    [Serializable]
    private struct AttackData
    {
        [Min(1)] public int Damage;
        [Min(0f)] public float Startup;
        [Min(0f)] public float Active;
        [Min(0f)] public float Recovery;
        [Min(0f)] public float HurtDuration;
        public Vector2 HitboxOffset;
        public Vector2 HitboxSize;

        public AttackData(int damage, float startup, float active, float recovery, float hurtDuration,
            Vector2 hitboxOffset, Vector2 hitboxSize)
        {
            Damage = damage;
            Startup = startup;
            Active = active;
            Recovery = recovery;
            HurtDuration = hurtDuration;
            HitboxOffset = hitboxOffset;
            HitboxSize = hitboxSize;
        }
    }

    [SerializeField] private FighterHealth opponent;
    [SerializeField] private AttackData peck = new AttackData(8, 0.12f, 0.08f, 0.22f, 0.18f,
        new Vector2(0.80f, 1.28f), new Vector2(0.90f, 0.40f));
    [SerializeField] private AttackData kick = new AttackData(16, 0.20f, 0.10f, 0.35f, 0.28f,
        new Vector2(1.00f, 0.82f), new Vector2(1.16f, 0.68f));

    private FighterMovement movement;
    private FighterHealth health;
    private Rigidbody2D body;
    private Attack queuedAttack;
    private AttackData currentAttack;
    private double phaseTime;
    private bool hitOpponent;
    private bool usedAirKick;

    public AttackPhase Phase { get; private set; }
    public bool IsAttacking => Phase != AttackPhase.Idle;
    public int FacingDirection { get; private set; } = 1;

    private void Awake()
    {
        movement = GetComponent<FighterMovement>();
        health = GetComponent<FighterHealth>();
        body = GetComponent<Rigidbody2D>();
    }

    private void OnDisable()
    {
        queuedAttack = Attack.None;
        Phase = AttackPhase.Idle;
        usedAirKick = false;
    }

    public void QueueAttack(Attack attack)
    {
        if (!IsAttacking && queuedAttack == Attack.None)
            queuedAttack = attack;
    }

    private void FixedUpdate()
    {
        Attack requested = queuedAttack;
        queuedAttack = Attack.None;
        bool grounded = movement.IsGrounded;
        if (grounded)
            usedAirKick = false;

        if ((health.IsHurt && !health.WasHitThisPhysicsStep) ||
            (health.IsDefeated && !health.WasHitThisPhysicsStep))
        {
            Phase = AttackPhase.Idle;
            return;
        }

        if (!IsAttacking)
        {
            if (requested == Attack.None || (!grounded && (requested == Attack.Peck || usedAirKick)))
                return;

            BeginAttack(requested, grounded);
        }

        // A small tolerance keeps authored phase boundaries aligned to the physics step.
        double elapsed = Time.fixedTimeAsDouble - phaseTime + 0.00001;
        float activeEnd = currentAttack.Startup + currentAttack.Active;
        if (elapsed < currentAttack.Startup)
            Phase = AttackPhase.Startup;
        else if (elapsed < activeEnd)
        {
            Phase = AttackPhase.Active;
            TryHit();
        }
        else
            Phase = elapsed < activeEnd + currentAttack.Recovery ? AttackPhase.Recovery : AttackPhase.Idle;
    }

    private void BeginAttack(Attack attack, bool grounded)
    {
        currentAttack = attack == Attack.Peck ? peck : kick;
        phaseTime = Time.fixedTimeAsDouble;
        Phase = AttackPhase.Startup;
        hitOpponent = false;
        usedAirKick |= !grounded;

        if (opponent != null)
            FacingDirection = opponent.transform.position.x < body.position.x ? -1 : 1;
    }

    private void TryHit()
    {
        if (hitOpponent || opponent == null || opponent == health)
            return;

        BoxCollider2D hurtbox = opponent.Hurtbox;
        if (hurtbox == null || !hurtbox.isActiveAndEnabled)
            return;

        Vector2 offset = currentAttack.HitboxOffset;
        var center = body.position + new Vector2(offset.x * FacingDirection, offset.y);
        // Prototype fighters use upright BoxCollider2D hurtboxes.
        Vector2 halfSize = currentAttack.HitboxSize * 0.5f;
        Bounds target = hurtbox.bounds;
        if (center.x + halfSize.x <= target.min.x || center.x - halfSize.x >= target.max.x ||
            center.y + halfSize.y <= target.min.y || center.y - halfSize.y >= target.max.y)
            return;

        hitOpponent = true;
        opponent.TakeHit(currentAttack.Damage, currentAttack.HurtDuration);
    }

    public void ResetForRound(int facingDirection)
    {
        queuedAttack = Attack.None;
        currentAttack = default;
        phaseTime = 0;
        hitOpponent = false;
        usedAirKick = false;
        Phase = AttackPhase.Idle;
        FacingDirection = facingDirection < 0 ? -1 : 1;
    }
}
