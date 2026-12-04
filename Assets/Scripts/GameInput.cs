using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameInput : MonoBehaviour
{
    public event EventHandler OnInteraction;
    public event EventHandler OnInteractionAlternate;
    private PlayerInputActions  inputActions;

    private void Awake()
    {
        inputActions = new();
        inputActions.Enable();

        inputActions.Player.Interact.performed += Interact_Performed; 
        inputActions.Player.InteractAlternate.performed += InteractAlternate_Performed; 
    }

    private void InteractAlternate_Performed(InputAction.CallbackContext context)
    {
        OnInteractionAlternate?.Invoke(this, EventArgs.Empty);
    }

    private void Interact_Performed(InputAction.CallbackContext context)
    {
        OnInteraction?.Invoke(this, EventArgs.Empty);
    }

    public Vector3 GetMovementVectorNormalized()
    {
        Vector2 input = inputActions.Player.Move.ReadValue<Vector2>();

        return new Vector3(input.x,0f,input.y).normalized;
    }
}
