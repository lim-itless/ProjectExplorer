using UnityEngine;

public class PlayerGroundChecker : MonoBehaviour
{
    [SerializeField] private Transform GroundCheckPoint;
    [SerializeField] private float _groundCheckRadius = 0.25f;
    [SerializeField] private LayerMask _groundLayer;

    public bool IsGrounded { get; private set; }

    private void FixedUpdate()
    {
        CheckGround();
    }

    private void CheckGround()
    {
        IsGrounded = Physics.CheckSphere(GroundCheckPoint.position, _groundCheckRadius, _groundLayer);
    }
}