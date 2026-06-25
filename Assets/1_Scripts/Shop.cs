using System;
using System.Collections.Generic;
using UnityEngine;

public class Shop : MonoBehaviour
{
    [SerializeField] private PlayerWallet PlayerWallet;
    [SerializeField] private Inventory Inventory;
    [SerializeField] private List<ItemData> _shopItems = new List<ItemData>();

    public event Action<string> OnShopMessageChanged;

    public IReadOnlyList<ItemData> ShopItems => _shopItems;

    public bool BuyItem(int index)
    {
        if (index < 0 || index >= _shopItems.Count)
        {
            OnShopMessageChanged?.Invoke("No Items.");
            return false;
        }

        ItemData itemData = _shopItems[index];

        if (PlayerWallet.SpendGold(itemData.Price) == false)
        {
            OnShopMessageChanged?.Invoke("Not Enough Gold.");
            Debug.Log("Not Enough Gold.");
            return false;
        }

        Inventory.AddItem(itemData, 1);
        OnShopMessageChanged?.Invoke($"{itemData.ItemName} Added to Inventory.");

        Debug.Log($"Current Gold : {PlayerWallet.Gold}");

        return true;
    }
}