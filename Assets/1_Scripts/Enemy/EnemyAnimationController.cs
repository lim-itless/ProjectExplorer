using UnityEngine;

public class EnemyAnimationController : MonoBehaviour
{
    [SerializeField] private Animator Animator_Enemy;

    private static readonly int IsMoveHash = Animator.StringToHash("IsMove");
    private static readonly int AttackTriggerHash = Animator.StringToHash("AttackTrigger");

    public void SetMove(bool isMove)
    {
        Animator_Enemy.SetBool(IsMoveHash, isMove);
    }

    public void PlayAttack()
    {
        Animator_Enemy.SetTrigger(AttackTriggerHash);
    }
}