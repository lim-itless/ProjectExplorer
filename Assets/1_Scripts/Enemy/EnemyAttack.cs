using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    [SerializeField] private EnemyAnimationController EnemyAnimationController;
    [SerializeField] private int _damage = 10;
    [SerializeField] private float _attackInterval = 1f;

    private float _timer;

    private void OnTriggerStay(Collider other)
    {
        PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();

        if (playerHealth == null)
        {
            return;
        }

        _timer += Time.deltaTime;

        if (_timer < _attackInterval)
        {
            return;
        }

        _timer = 0f;

        playerHealth.TakeDamage(_damage, transform.position);
        EnemyAnimationController.PlayAttack();
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.GetComponent<PlayerHealth>() == null)
        {
            return;
        }

        _timer = 0f;
    }
}
