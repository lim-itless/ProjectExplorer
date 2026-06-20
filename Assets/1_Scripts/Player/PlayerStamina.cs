using UnityEngine;

public class PlayerStamina : MonoBehaviour
{
    [SerializeField] private float _maxStamina = 100f;
    [SerializeField] private float _decreaseSpeed = 25f;
    [SerializeField] private float _recoverSpeed = 15f;

    public float CurrentStamina { get; private set; }
    public float MaxStamina => _maxStamina;
    public bool CanRun => CurrentStamina > 0f;

    private void Awake()
    {
        CurrentStamina = _maxStamina;
    }

    private void Update()
    {
        UpdateStamina();
    }

    private void UpdateStamina()
    {
        bool isMove = InputManager.Instance.MoveInput.sqrMagnitude > 0.01f;
        bool isRunPressed = InputManager.Instance.IsRunPressed;

        if (isMove && isRunPressed && CanRun)
        {
            CurrentStamina -= _decreaseSpeed * Time.deltaTime;
        }
        else
        {
            CurrentStamina += _recoverSpeed * Time.deltaTime;
        }

        CurrentStamina = Mathf.Clamp(CurrentStamina, 0f, _maxStamina);
    }
}