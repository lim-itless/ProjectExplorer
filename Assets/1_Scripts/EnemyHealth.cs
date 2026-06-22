using System;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private int _maxHp = 30;

    public event Action<int, int> OnHpChanged;
    public event Action OnDied;

    public int CurrentHp { get; private set; }
    public int MaxHp => _maxHp;
    public bool IsDead => CurrentHp <= 0;

    private void Awake()
    {
        CurrentHp = _maxHp;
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

    private void Die()
    {
        OnDied?.Invoke();
        Destroy(gameObject);
    }
}