using UnityEngine;
using UnityEngine.UI;

public class HUD : MonoBehaviour
{
    [SerializeField] private Slider Slider_Stamina;
    [SerializeField] private PlayerStamina PlayerStamina;

    private void OnEnable()
    {
        if (PlayerStamina == null)
        {
            return;
        }
        PlayerStamina.OnStaminaChanged += RefreshStamina;
        RefreshStamina(PlayerStamina.CurrentStamina, PlayerStamina.MaxStamina);
    }

    private void OnDisable()
    {
        PlayerStamina.OnStaminaChanged -= RefreshStamina;
    }

    private void RefreshStamina(float currentStamina, float maxStamina)
    {
        Slider_Stamina.value = currentStamina / maxStamina;
    }
}