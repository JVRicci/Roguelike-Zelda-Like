using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputHandler : MonoBehaviour
{
    public Vector2 MoveInput { get; private set; }

    public event Action OnAttackPressed;
    public event Action OnAttackReleased;
    public event Action OnDodgePressed;

    private InputAction moveAction;
    private InputAction attackAction;
    private InputAction dodgeAction;

    private void Awake()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        attackAction = InputSystem.actions.FindAction("Attack");
        dodgeAction = InputSystem.actions.FindAction("Jump");
    }

    private void OnEnable()
    {
        moveAction?.Enable();

        if (attackAction != null)
        {
            attackAction.Enable();
            attackAction.performed += HandleAttackPerformed;
            attackAction.canceled += HandleAttackCanceled;
        }

        if (dodgeAction != null)
        {
            dodgeAction.Enable();
            dodgeAction.performed += HandleDodgePerformed;
        }
    }

    private void OnDisable()
    {
        moveAction?.Disable();

        if (attackAction != null)
        {
            attackAction.performed -= HandleAttackPerformed;
            attackAction.canceled -= HandleAttackCanceled;
            attackAction.Disable();
        }

        if (dodgeAction != null)
        {
            dodgeAction.performed -= HandleDodgePerformed;
            dodgeAction.Disable();
        }
    }

    void Update()
    {
        MoveInput = moveAction != null ? moveAction.ReadValue<Vector2>() : Vector2.zero;
    }

    private void HandleAttackPerformed(InputAction.CallbackContext context) => OnAttackPressed?.Invoke();
    private void HandleAttackCanceled(InputAction.CallbackContext context) => OnAttackReleased?.Invoke();
    private void HandleDodgePerformed(InputAction.CallbackContext context) => OnDodgePressed?.Invoke();
}
