using TMPro;
using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] private GameObject Panel_Inventory;
    [SerializeField] private Inventory Inventory;
    [SerializeField] private TMP_Text Text_ItemList;

    private bool _isOpen;

    private void Update()
    {
        ToggleInventory();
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