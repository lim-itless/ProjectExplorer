using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private Transform PlayerTransform;
    [SerializeField] private EnemyAnimationController EnemyAnimationController;
    [SerializeField] private float _moveSpeed = 2.5f;
    [SerializeField] private float _stopDistance = 1.5f;
    [SerializeField] private float _turnSpeed = 10f;

    private bool _isDetected;

    private void Update()
    {
        MoveToPlayer();
    }

    public void SetDetected(bool isDetected)
    {
        _isDetected = isDetected;
    }

    private void MoveToPlayer()
    {
        if (_isDetected == false)
        {
            EnemyAnimationController.SetMove(false);
            return;
        }

        Vector3 direction = PlayerTransform.position - transform.position;
        direction.y = 0f;

        if (direction.magnitude <= _stopDistance)
        {
            EnemyAnimationController.SetMove(false);
            return;
        }

        EnemyAnimationController.SetMove(true);

        Vector3 moveDirection = direction.normalized;
        transform.position += moveDirection * _moveSpeed * Time.deltaTime;

        Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, _turnSpeed * Time.deltaTime);
    }
}