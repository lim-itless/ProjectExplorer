using TMPro;
using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] private PlayerHealth PlayerHealth;
    [SerializeField] private Inventory Inventory;
    [SerializeField] private GameObject Panel_Inventory;
    [SerializeField] private TMP_Text Text_ItemList;

    private int _selectedItemId = -1;
    private bool _isOpen;

    private void Update()
    {
        ToggleInventory();
        SelectItem();
        UseSelectedItem();
    }

    private void SelectItem()
    {
        if (_isOpen == false)
        {
            return;
        }

        int selectedIndex = -1;

        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            selectedIndex = 0;
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            selectedIndex = 1;
        }

        if (selectedIndex < 0)
        {
            return;
        }

        int currentIndex = 0;

        foreach (ItemInstance item in Inventory.Items.Values)
        {
            if (currentIndex == selectedIndex)
            {
                _selectedItemId = item.ItemId;

                Debug.Log($"선택된 아이템 : {item.ItemName}");

                RefreshInventory();
                return;
            }

            currentIndex++;
        }
    }

    private void UseSelectedItem()
    {
        if (_isOpen == false)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.U) == false)
        {
            return;
        }

        if (_selectedItemId < 0)
        {
            Debug.Log("선택된 아이템이 없습니다.");
            return;
        }

        if (Inventory.UseItem(_selectedItemId, out ItemData itemData) == false)
        {
            Debug.Log("선택된 아이템을 사용할 수 없습니다.");
            _selectedItemId = -1;
            RefreshInventory();
            return;
        }

        if (itemData.ItemType == ItemType.Consumable)
        {
            PlayerHealth.Heal(itemData.HealAmount);
        }

        Debug.Log($"사용 아이템 ID : {itemData.ItemId}");
        Debug.Log($"회복량 : {itemData.HealAmount}");

        _selectedItemId = -1;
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

        int index = 1;

        foreach (ItemInstance item in Inventory.Items.Values)
        {
            string selectedText = item.ItemId == _selectedItemId ? " <color=red> [selected]</color>" : string.Empty;

            Text_ItemList.text += $"{item.ItemName}  x {item.Count}{selectedText}\n";

            index++;
        }
    }
}