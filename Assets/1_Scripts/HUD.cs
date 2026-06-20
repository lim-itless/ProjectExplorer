using UnityEngine;
using UnityEngine.UI;

public class UIHud : MonoBehaviour
{
    [SerializeField] private Slider Slider_Stamina;
    [SerializeField] private PlayerStamina PlayerStamina;

    private void Update()
    {
        RefreshStamina();
    }

    private void RefreshStamina()
    {
        if (PlayerStamina == null)
        {
            return;
        }

        Slider_Stamina.value = PlayerStamina.CurrentStamina / PlayerStamina.MaxStamina;
    }
}