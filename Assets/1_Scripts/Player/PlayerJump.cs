using UnityEngine;

public class PlayerJump : MonoBehaviour
{
    [SerializeField] private Rigidbody Rigidbody_Player;
    [SerializeField] private PlayerGroundChecker GroundChecker;
    [SerializeField] private float _jumpForce = 5f;
    [SerializeField] private int _maxJumpCount = 2;

    private int _currentJumpCount;
    private bool _isJumpRequested;

    private void Update()
    {
        if (InputManager.Instance.IsJumpPressed)
        {
            _isJumpRequested = true;
        }
    }

    private void FixedUpdate()
    {
        ResetJumpCount();
        Jump();
    }

    private void ResetJumpCount()
    {
        if (GroundChecker.IsGrounded)
        {
            _currentJumpCount = 0;
        }
    }

    private void Jump()
    {
        if (_isJumpRequested == false)
        {
            return;
        }

        _isJumpRequested = false;

        if (_currentJumpCount >= _maxJumpCount)
        {
            return;
        }

        _currentJumpCount++;

        Vector3 velocity = Rigidbody_Player.linearVelocity;
        velocity.y = 0f;
        Rigidbody_Player.linearVelocity = velocity;

        Rigidbody_Player.AddForce(Vector3.up * _jumpForce, ForceMode.Impulse);
    }
}