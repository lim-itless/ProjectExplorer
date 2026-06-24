using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    [SerializeField] private ItemData _itemData;
    [SerializeField] private int _count = 1;

    private void OnTriggerEnter(Collider other)
    {
        Inventory inventory = other.GetComponent<Inventory>();

        if (inventory == null)
        {
            return;
        }

        inventory.AddItem(_itemData, _count);
        Destroy(gameObject);
    }
}