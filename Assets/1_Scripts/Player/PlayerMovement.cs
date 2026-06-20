using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private Transform CameraTransform;
    [SerializeField] private PlayerStamina PlayerStamina;
    [SerializeField] private Rigidbody Rigidbody_Player;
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

        bool canRun = isRunPressed && PlayerStamina.CanRun;
        float moveSpeed = canRun ? _runSpeed : _walkSpeed;

        Vector3 forward = CameraTransform.forward;
        Vector3 right = CameraTransform.right;

        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        _moveDirection = (forward * moveInput.y + right * moveInput.x).normalized;

        Vector3 velocity = _moveDirection * moveSpeed;
        velocity.y = Rigidbody_Player.linearVelocity.y;

        Rigidbody_Player.linearVelocity = velocity;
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