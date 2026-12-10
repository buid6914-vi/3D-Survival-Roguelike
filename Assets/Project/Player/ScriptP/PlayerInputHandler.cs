using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputHandler : MonoBehaviour
{
    public Vector3 MoveInput { get; private set; }
    public Vector2 AimInput { get; private set; }
    public bool IsMoving => MoveInput.sqrMagnitude > 0.01f;
    public bool IsManualAiming => AimInput.sqrMagnitude > 0.05f;
    public bool DashTriggered { get; private set; }

    private PlayerInputActions inputActions;
    private float dashBufferTimer;
    private const float DashBufferDuration = 0.15f;

    private void Awake()
    {
        inputActions = new PlayerInputActions();
    }

    private void OnEnable()
    {
        inputActions.Player.Enable();
        inputActions.Player.Move.performed += OnMove;
        inputActions.Player.Move.canceled += OnMove;

        inputActions.Player.Look.performed += OnLook;
        inputActions.Player.Look.canceled += OnLook;

        inputActions.Player.Jump.performed += OnDash;
    }

    private void OnDisable()
    {
        inputActions.Player.Move.performed -= OnMove;
        inputActions.Player.Move.canceled -= OnMove;

        inputActions.Player.Look.performed -= OnLook;
        inputActions.Player.Look.canceled -= OnLook;

        inputActions.Player.Jump.performed -= OnDash;
        inputActions.Player.Disable();
    }

    private void Update()
    {
        if (DashTriggered)
        {
            dashBufferTimer -= Time.deltaTime;
            if (dashBufferTimer <= 0f)
            {
                DashTriggered = false;
            }
        }
    }

    private void OnMove(InputAction.CallbackContext ctx)
    {
        // Đọc Vector2 chuẩn từ Virtual Joystick hoặc WASD
        Vector2 raw = ctx.ReadValue<Vector2>();
        MoveInput = new Vector3(raw.x, 0f, raw.y);
        if (MoveInput.sqrMagnitude > 1f) MoveInput.Normalize();
    }

    private void OnLook(InputAction.CallbackContext ctx)
    {
        AimInput = ctx.ReadValue<Vector2>();
    }

    private void OnDash(InputAction.CallbackContext ctx)
    {
        DashTriggered = true;
        dashBufferTimer = DashBufferDuration;
    }

    // Cho phép gọi trực tiếp từ sự kiện OnClick() của nút UI Dash trên màn hình
    public void TriggerDashFromUI()
    {
        DashTriggered = true;
        dashBufferTimer = DashBufferDuration;
    }

    public void ConsumeDash()
    {
        DashTriggered = false;
        dashBufferTimer = 0f;
    }
}