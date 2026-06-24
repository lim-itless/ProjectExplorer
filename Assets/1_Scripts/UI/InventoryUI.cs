using NUnit.Framework.Interfaces;
using TMPro;
using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] private PlayerHealth PlayerHealth;
    [SerializeField] private Inventory Inventory;
    [SerializeField] private GameObject Panel_Inventory;
    [SerializeField] private TMP_Text Text_ItemList;

    private bool _isOpen;

    private void Update()
    {
        ToggleInventory();
        UseHealPotion();
    }

    private void UseHealPotion()
    {
        if (_isOpen == false)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.U) == false)
        {
            return;
        }

        if (Inventory.UseItem(1001, out ItemData itemData) == false)
        {
            return;
        }

        PlayerHealth.Heal(itemData.HealAmount);

        Debug.Log($"사용 아이템 ID : {itemData.ItemId}");
        Debug.Log($"회복량 : {itemData.HealAmount}");

        RefreshInventory();
    }

    private void ToggleInventory()
    {
        if (Input.GetKeyDown(KeyCode.I) == false)
        {
            return;
        }

        _isOpen = !_isOpen;
        Panel_Inventory.SetActive(_isOpen);

        if (_isOpen)
        {
            RefreshInventory();
        }
    }

    private void RefreshInventory()
    {
        Text_ItemList.text = string.Empty;

        foreach (ItemInstance item in Inventory.Items.Values)
        {
            Text_ItemList.text +=
                $"{item.ItemName} x{item.Count}\n";
        }
    }
}