using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private PlayerStamina _stamina;
    [SerializeField] private Rigidbody _rigidbody;
    [SerializeField] private float _walkSpeed = 3.5f;
    [SerializeField] private float _runSpeed = 6f;
    [SerializeField] private float _turnSpeed = 12f;

    private Vector3 _moveDirection;

    private void FixedUpdate()
    {
        Move();
        Rotate();
    }

    private void Move()
    {
        Vector2 moveInput = InputManager.Instance.MoveInput;
        bool isRunPressed = InputManager.Instance.IsRunPressed;

        bool canRun = isRunPressed && _stamina.CanRun;
        float moveSpeed = canRun ? _runSpeed : _walkSpeed;

        _moveDirection = new Vector3(moveInput.x, 0f, moveInput.y).normalized;

        Vector3 velocity = _moveDirection * moveSpeed;
        velocity.y = _rigidbody.linearVelocity.y;

        _rigidbody.linearVelocity = velocity;
    }

    private void Rotate()
    {
        if (_moveDirection.sqrMagnitude <= 0.01f)
        {
            return;
        }

        Quaternion targetRotation = Quaternion.LookRotation(_moveDirection);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, _turnSpeed * Time.fixedDeltaTime);
    }
}