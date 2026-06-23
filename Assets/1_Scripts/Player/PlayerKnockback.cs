using UnityEngine;

public class PlayerKnockback : MonoBehaviour
{
    [SerializeField] private Rigidbody Rigidbody_Player;
    [SerializeField] private float _knockbackForce = 6f;
    [SerializeField] private float _upForce = 2f;

    public void ApplyKnockback(Vector3 attackerPosition)
    {
        Vector3 direction = transform.position - attackerPosition;
        direction.y = 0f;
        direction.Normalize();

        Vector3 force = direction * _knockbackForce;
        force.y = _upForce;

        Rigidbody_Player.AddForce(force, ForceMode.Impulse);
    }
}