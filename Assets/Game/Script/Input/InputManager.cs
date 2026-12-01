using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using static GameInputAction;

public class InputManager : MonoBehaviour, IPlayerActions
{
    private GameInputAction _inputAction;

    public UnityEvent<Vector2> OnMoveInput;

    public void OnInteract(InputAction.CallbackContext context)
    {
        if(context.performed)
        {
            Debug.Log("Interact");
        }
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        OnMoveInput?.Invoke(context.ReadValue<Vector2>());
    }

    private void Awake()
    {
        _inputAction = new GameInputAction();

        _inputAction.Enable();

        _inputAction.Player.Enable();

        _inputAction.Player.SetCallbacks(this);

    }



}
