using UnityEngine;

public class PlayerAnimationController : MonoBehaviour
{
    [SerializeField] private Animator _animator;
    [SerializeField] private PlayerGroundChecker _groundChecker;

    private static readonly int HorHash = Animator.StringToHash("Hor");
    private static readonly int VertHash = Animator.StringToHash("Vert");
    private static readonly int StateHash = Animator.StringToHash("State");
    private static readonly int IsJumpHash = Animator.StringToHash("IsJump");

    private void Update()
    {
        UpdateMoveAnimation();
        UpdateJumpAnimation();
    }

    private void UpdateMoveAnimation()
    {
        Vector2 moveInput = InputManager.Instance.MoveInput;
        bool isRunPressed = InputManager.Instance.IsRunPressed;

        float state = isRunPressed && moveInput.sqrMagnitude > 0.01f ? 1f : 0f;

        _animator.SetFloat(HorHash, moveInput.x, 0.1f, Time.deltaTime);
        _animator.SetFloat(VertHash, moveInput.y, 0.1f, Time.deltaTime);
        _animator.SetFloat(StateHash, state, 0.1f, Time.deltaTime);
    }

    private void UpdateJumpAnimation()
    {
        _animator.SetBool(IsJumpHash, _groundChecker.IsGrounded == false);
    }
}