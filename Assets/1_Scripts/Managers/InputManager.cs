using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    public static InputManager Instance { get; private set; }
    public bool IsAttackPressed { get; private set; }

    private PlayerInputActions _inputActions;

    public Vector2 MoveInput { get; private set; }
    public Vector2 LookInput { get; private set; }
    public bool IsRunPressed { get; private set; }

    public bool IsJumpPressed { get; private set; }
    public float ZoomInput { get; private set; }

    private void Awake()
    {
        Initialize();
    }

    private void OnEnable()
    {
        _inputActions?.Enable();
    }

    private void OnDisable()
    {
        _inputActions?.Disable();
    }

    private void Update()
    {
        UpdateInput();
    }

    private void Initialize()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        _inputActions = new PlayerInputActions();
    }

    private void UpdateInput()
    {
        MoveInput = _inputActions.Player.Move.ReadValue<Vector2>();
        LookInput = _inputActions.Player.Look.ReadValue<Vector2>();
        IsRunPressed = _inputActions.Player.Run.IsPressed();
        IsJumpPressed = _inputActions.Player.Jump.WasPressedThisFrame();
        ZoomInput = _inputActions.Player.Zoom.ReadValue<float>();
        IsAttackPressed = _inputActions.Player.Attack.WasPressedThisFrame();
    }
}