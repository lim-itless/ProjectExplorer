using UnityEngine;
using UnityEngine.UI;

public class UIHud : MonoBehaviour
{
    [SerializeField] private Slider Slider_Stamina;
    [SerializeField] private PlayerStamina _playerStamina;

    private void Update()
    {
        RefreshStamina();
    }

    private void RefreshStamina()
    {
        if (_playerStamina == null)
        {
            return;
        }

        Slider_Stamina.value = _playerStamina.CurrentStamina / _playerStamina.MaxStamina;
    }
}