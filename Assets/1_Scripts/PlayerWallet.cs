using System;
using UnityEngine;

public class PlayerWallet : MonoBehaviour
{
    [SerializeField] private int _startGold = 100;

    public event Action<int> OnGoldChanged;

    public int Gold { get; private set; }

    private void Awake()
    {
        Gold = _startGold;
    }

    private void Start()
    {
        OnGoldChanged?.Invoke(Gold);
    }

    public bool HasEnoughGold(int price)
    {
        return Gold >= price;
    }

    public bool SpendGold(int price)
    {
        if (HasEnoughGold(price) == false)
        {
            return false;
        }

        Gold -= price;
        OnGoldChanged?.Invoke(Gold);
        return true;
    }

    public void AddGold(int amount)
    {
        Gold += amount;
        OnGoldChanged?.Invoke(Gold);
    }
}