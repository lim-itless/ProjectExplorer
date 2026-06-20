using UnityEngine;

public class PlayerJump : MonoBehaviour
{
    [SerializeField] private Rigidbody _rigidbody;
    [SerializeField] private PlayerGroundChecker _groundChecker;
    [SerializeField] private float _jumpForce = 5f;
    [SerializeField] private int _maxJumpCount = 2;

    private int _currentJumpCount;

    private void Update()
    {
        ResetJumpCount();
        Jump();
    }

    private void ResetJumpCount()
    {
        if (_groundChecker.IsGrounded)
        {
            _currentJumpCount = 0;
        }
    }

    private void Jump()
    {
        if (InputManager.Instance.IsJumpPressed == false)
        {
            return;
        }

        if (_currentJumpCount >= _maxJumpCount)
        {
            return;
        }

        _currentJumpCount++;

        Vector3 velocity = _rigidbody.linearVelocity;
        velocity.y = 0f;
        _rigidbody.linearVelocity = velocity;

        _rigidbody.AddForce(Vector3.up * _jumpForce, ForceMode.Impulse);
    }
}