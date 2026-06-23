using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private PlayerKnockback PlayerKnockback;
    [SerializeField] private int _maxHp = 100;

    public event Action<int, int> OnHpChanged;
    public event Action OnDied;

    public int CurrentHp { get; private set; }
    public int MaxHp => _maxHp;
    public bool IsDead => CurrentHp <= 0;

    private void Awake()
    {
        CurrentHp = _maxHp;
    }

    private void Start()
    {
        OnHpChanged?.Invoke(CurrentHp, _maxHp);
    }

    public void TakeDamage(int damage)
    {
        if (IsDead)
        {
            return;
        }

        CurrentHp = Mathf.Clamp(CurrentHp - damage, 0, _maxHp);
        OnHpChanged?.Invoke(CurrentHp, _maxHp);

        if (IsDead)
        {
            Die();
        }
    }

    public void TakeDamage(int damage, Vector3 attackerPosition)
    {
        TakeDamage(damage);

        if (IsDead)
        {
            return;
        }

        PlayerKnockback.ApplyKnockback(attackerPosition);
    }

    public void Heal(int amount)
    {
        if (IsDead)
        {
            return;
        }

        CurrentHp = Mathf.Clamp(CurrentHp + amount, 0, _maxHp);
        OnHpChanged?.Invoke(CurrentHp, _maxHp);
    }

    private void Die()
    {
        OnDied?.Invoke();
        Debug.Log("Player Dead");
    }
}