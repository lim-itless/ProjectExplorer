public class ItemInstance
{
    public ItemData ItemData { get; private set; }
    public int Count { get; private set; }

    public int ItemId => ItemData.ItemId;
    public string ItemName => ItemData.ItemName;

    public ItemInstance(ItemData itemData, int count)
    {
        ItemData = itemData;
        Count = count;
    }

    public void AddCount(int count)
    {
        Count += count;
    }

    public void RemoveCount(int count)
    {
        Count -= count;

        if (Count < 0)
        {
            Count = 0;
        }
    }
}