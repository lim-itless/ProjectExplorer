using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    private readonly Dictionary<int, ItemInstance> _items = new Dictionary<int, ItemInstance>();

    public IReadOnlyDictionary<int, ItemInstance> Items => _items;

    public void AddItem(ItemData itemData, int count)
    {
        if (itemData == null)
        {
            return;
        }

        if (_items.TryGetValue(itemData.ItemId, out ItemInstance itemInstance))
        {
            itemInstance.AddCount(count);
        }
        else
        {
            _items.Add(itemData.ItemId, new ItemInstance(itemData, count));
        }

        Debug.Log($"{itemData.ItemName} 획득! / 수량 : {_items[itemData.ItemId].Count} 개");
    }

    public bool TryGetItem(int itemId, out ItemInstance itemInstance)
    {
        return _items.TryGetValue(itemId, out itemInstance);
    }

    public void RemoveItem(int itemId, int count)
    {
        if (_items.TryGetValue(itemId, out ItemInstance itemInstance) == false)
        {
            return;
        }

        itemInstance.RemoveCount(count);

        if (itemInstance.Count <= 0)
        {
            _items.Remove(itemId);
        }
    }

    public bool UseItem(int itemId, out ItemData itemData)
    {
        itemData = null;

        if (_items.TryGetValue(itemId, out ItemInstance itemInstance) == false)
        {
            return false;
        }

        itemData = itemInstance.ItemData;

        itemInstance.RemoveCount(1);

        if (itemInstance.Count <= 0)
        {
            _items.Remove(itemId);
        }

        return true;
    }
}