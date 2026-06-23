using UnityEngine;
using UnityEngine.UI;

public class HUD : MonoBehaviour
{
    [SerializeField] private Slider Slider_Stamina;
    [SerializeField] private Slider Slider_Hp;
    [SerializeField] private PlayerStamina PlayerStamina;
    [SerializeField] private PlayerHealth PlayerHealth;

    private void OnEnable()
    {
        if (PlayerStamina == null)
        {
            return;
        }

        PlayerStamina.OnStaminaChanged += RefreshStamina;
        RefreshStamina(PlayerStamina.CurrentStamina, PlayerStamina.MaxStamina);
        PlayerHealth.OnHpChanged += RefreshHp;
        RefreshHp(PlayerHealth.CurrentHp, PlayerHealth.MaxHp);
    }

    private void OnDisable()
    {
        PlayerStamina.OnStaminaChanged -= RefreshStamina;
        PlayerHealth.OnHpChanged -= RefreshHp;
    }

    private void RefreshStamina(float currentStamina, float maxStamina)
    {
        Slider_Stamina.value = currentStamina / maxStamina;
    }

    private void RefreshHp(int currentHp, int maxHp)
    {
        Slider_Hp.value = (float)currentHp / maxHp;
    }
}