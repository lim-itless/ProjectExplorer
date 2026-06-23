using UnityEngine;

public class PlayerAnimationController : MonoBehaviour
{
    [SerializeField] private Animator Animator_Player;
    [SerializeField] private PlayerGroundChecker GroundChecker;
    [SerializeField] private PlayerStamina PlayerStamina;

    private static readonly int HorHash = Animator.StringToHash("Hor");
    private static readonly int VertHash = Animator.StringToHash("Vert");
    private static readonly int StateHash = Animator.StringToHash("State");
    private static readonly int IsJumpHash = Animator.StringToHash("IsJump");
    private static readonly int AttackTriggerHash = Animator.StringToHash("AttackTrigger");

    private void Update()
    {
        RefreshMoveAnimation();
        RefreshJumpAnimation();
    }

    private void RefreshMoveAnimation()
    {
        Vector2 moveInput = InputManager.Instance.MoveInput;
        bool isRunPressed = InputManager.Instance.IsRunPressed;

        float state = PlayerStamina.CanRun && isRunPressed && moveInput.sqrMagnitude > 0.01f ? 1f : 0f;

        Animator_Player.SetFloat(HorHash, moveInput.x, 0.1f, Time.deltaTime);
        Animator_Player.SetFloat(VertHash, moveInput.y, 0.1f, Time.deltaTime);
        Animator_Player.SetFloat(StateHash, state, 0.1f, Time.deltaTime);
    }

    private void RefreshJumpAnimation()
    {
        Animator_Player.SetBool(IsJumpHash, GroundChecker.IsGrounded == false);
    }

    public void PlayAttackAnimation()
    {
        Animator_Player.SetTrigger(AttackTriggerHash);
    }
}