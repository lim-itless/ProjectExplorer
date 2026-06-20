using UnityEngine;

public class PlayerJump : MonoBehaviour
{
    [SerializeField] private Rigidbody _rigidbody;
    [SerializeField] private PlayerGroundChecker _groundChecker;
    [SerializeField] private float _jumpForce = 5f;

    private void FixedUpdate()
    {
        Jump();
    }

    private void Jump()
    {
        if (InputManager.Instance.IsJumpPressed == false)
        {
            return;
        }

        if (_groundChecker.IsGrounded == false)
        {
            return;
        }

        _rigidbody.AddForce(Vector3.up * _jumpForce, ForceMode.Impulse);
    }
}