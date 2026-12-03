using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(FighterMovement))]
public sealed class PlayerInputController : MonoBehaviour
{
    private FighterMovement movement;
    private FighterCombat combat;
    private RoundManager roundManager;

    private void Awake()
    {
        movement = GetComponent<FighterMovement>();
        combat = GetComponent<FighterCombat>();
        roundManager = FindFirstObjectByType<RoundManager>();
    }

    private void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null)
        {
            movement.ClearInput();
            return;
        }

        if (roundManager != null && !roundManager.CanReceiveInput)
        {
            movement.ClearInput();
            return;
        }

        int horizontal = (keyboard.dKey.isPressed ? 1 : 0) - (keyboard.aKey.isPressed ? 1 : 0);
        movement.SetInput(horizontal, keyboard.wKey.wasPressedThisFrame, keyboard.sKey.isPressed);

        if (combat == null)
            return;

        if (keyboard.jKey.wasPressedThisFrame)
            combat.QueueAttack(FighterCombat.Attack.Peck);
        else if (keyboard.kKey.wasPressedThisFrame)
            combat.QueueAttack(FighterCombat.Attack.Kick);
    }

    private void OnDisable()
    {
        movement.ClearInput();
    }
}
