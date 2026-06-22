using UnityEngine;

public class HealObject : MonoBehaviour
{
    [SerializeField] private int _healAmount = 20;

    private void OnTriggerEnter(Collider other)
    {
        PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();

        if (playerHealth == null)
        {
            return;
        }

        playerHealth.Heal(_healAmount);
        Destroy(gameObject);
    }
}