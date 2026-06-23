using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private PlayerAnimationController PlayerAnimationController;
    [SerializeField] private Transform AttackPoint;
    [SerializeField] private LayerMask _enemyLayer;
    [SerializeField] private float _attackRadius = 1f;
    [SerializeField] private int _damage = 10;
    [SerializeField] private float _attackCoolTime = 0.5f;

    private float _lastAttackTime;

    private void Update()
    {
        Attack();
    }

    private void Attack()
    {
        if (InputManager.Instance.IsAttackPressed == false)
        {
            return;
        }

        if (Time.time < _lastAttackTime + _attackCoolTime)
        {
            return;
        }

        _lastAttackTime = Time.time;
        PlayerAnimationController.PlayAttackAnimation();

        Collider[] colliders = Physics.OverlapSphere(AttackPoint.position, _attackRadius, _enemyLayer);

        for (int i = 0; i < colliders.Length; i++)
        {
            EnemyHealth enemyHealth = colliders[i].GetComponent<EnemyHealth>();

            if (enemyHealth == null)
            {
                continue;
            }

            enemyHealth.TakeDamage(_damage);
        }
    }
}
