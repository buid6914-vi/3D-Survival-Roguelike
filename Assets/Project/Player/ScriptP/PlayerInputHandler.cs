using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputHandler : MonoBehaviour
{   
    
    public Vector3 MoveInput  { get; private set; }
    public bool IsMoving => MoveInput.sqrMagnitude > 0.01f;
    public bool JumpTriggered { get; private set; }
    public bool isFire { get; private set; }
    PlayerInputActions inputActions;

    void Awake()
    {
        inputActions = new PlayerInputActions();
    }

    void OnEnable()
    {
        inputActions.Player.Enable();
        inputActions.Player.Move.performed += OnMove;
        inputActions.Player.Move.canceled += OnMove;
        inputActions.Player.Jump.performed += OnJump;
        
    }

    void OnDisable()
    {
        inputActions.Player.Move.performed -= OnMove;
        inputActions.Player.Move.canceled -= OnMove;
        inputActions.Player.Jump.performed -= OnJump;
        
        inputActions.Player.Disable();
    }

    void OnMove(InputAction.CallbackContext ctx)
    {
        Vector3 rawInput = ctx.ReadValue<Vector3>();

        MoveInput = new Vector3(rawInput.x, 0f, rawInput.z).normalized;
    }
    void OnJump(InputAction.CallbackContext context)
    {
        JumpTriggered = true;
    }
    public void ConsumeJump()
    {
        JumpTriggered = false;
    }
    
}
