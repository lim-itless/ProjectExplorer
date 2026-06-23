using UnityEngine;

public class PlayerDeathHandler : MonoBehaviour
{
    [SerializeField] private PlayerHealth PlayerHealth;
    [SerializeField] private PlayerMovement PlayerMovement;
    [SerializeField] private PlayerJump PlayerJump;
    [SerializeField] private PlayerAttack PlayerAttack;
    [SerializeField] private PlayerFootstepSound PlayerFootstepSound;

    private void OnEnable()
    {
        PlayerHealth.OnDied += HandleDied;
    }

    private void OnDisable()
    {
        PlayerHealth.OnDied -= HandleDied;
    }

    private void HandleDied()
    {
        PlayerMovement.enabled = false;
        PlayerJump.enabled = false;
        PlayerAttack.enabled = false;
        PlayerFootstepSound.enabled = false;

        Debug.Log("Player Control Disabled");
    }
}