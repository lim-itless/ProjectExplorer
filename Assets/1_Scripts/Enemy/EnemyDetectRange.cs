using UnityEngine;

public class EnemyDetectRange : MonoBehaviour
{
    [SerializeField] private EnemyMovement EnemyMovement;

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<PlayerHealth>() == null)
        {
            return;
        }

        EnemyMovement.SetDetected(true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.GetComponent<PlayerHealth>() == null)
        {
            return;
        }

        EnemyMovement.SetDetected(false);
    }
}