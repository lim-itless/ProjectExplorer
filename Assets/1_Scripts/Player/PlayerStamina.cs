using System;
using UnityEngine;

public class PlayerStamina : MonoBehaviour
{
    [SerializeField] private float _maxStamina = 100f;
    [SerializeField] private float _decreaseSpeed = 25f;
    [SerializeField] private float _recoverSpeed = 15f;

    public event Action<float, float> OnStaminaChanged;

    public float CurrentStamina { get; private set; }
    public float MaxStamina => _maxStamina;
    public bool CanRun => CurrentStamina > 0f;

    private void Awake()
    {
        CurrentStamina = _maxStamina;
        OnStaminaChanged?.Invoke(CurrentStamina, _maxStamina);
    }

    private void Update()
    {
        UpdateStamina();
    }

    private void UpdateStamina()
    {
        bool isMove = InputManager.Instance.MoveInput.sqrMagnitude > 0.01f;
        bool isRunPressed = InputManager.Instance.IsRunPressed;

        float nextStamina = CurrentStamina;
        if (isMove && isRunPressed && CanRun)
        {
            nextStamina -= _decreaseSpeed * Time.deltaTime;
        }
        else
        {
            nextStamina += _recoverSpeed * Time.deltaTime;
        }

        SetStamina(nextStamina);
    }

    private void SetStamina(float stamina)
    {
        float clampedStamina = Mathf.Clamp(stamina, 0f, _maxStamina);

        if (Mathf.Approximately(CurrentStamina, clampedStamina))
        {
            return;
        }

        CurrentStamina = clampedStamina;
        OnStaminaChanged?.Invoke(CurrentStamina, _maxStamina);
    }
}