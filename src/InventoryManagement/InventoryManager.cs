namespace InventoryManagement;

public class InventoryManager
{
    private readonly List<InventoryItem> items = new();

    public void AddItem(InventoryItem item)
    {
        if (FindItemById(item.ProductId) is not null)
        {
            throw new ArgumentException("An item with this product ID already exists.", nameof(item));
        }

        items.Add(item);
    }

    public InventoryItem? FindItemById(int productId)
    {
        foreach (InventoryItem item in items)
        {
            if (item.ProductId == productId)
            {
                return item;
            }
        }

        return null;
    }

    public bool RemoveItemById(int productId)
    {
        InventoryItem? item = FindItemById(productId);

        if (item is null)
        {
            return false;
        }

        items.Remove(item);
        return true;
    }

    public bool RestockItem(int productId, int quantity)
    {
        InventoryItem? item = FindItemById(productId);

        if (item is null)
        {
            return false;
        }

        item.IncreaseStock(quantity);
        return true;
    }

    public bool SellItem(int productId, int quantity)
    {
        InventoryItem? item = FindItemById(productId);

        if (item is null)
        {
            return false;
        }

        item.DecreaseStock(quantity);
        return true;
    }

    public List<InventoryItem> GetAllItems()
    {
        return new List<InventoryItem>(items);
    }

    public List<InventoryItem> GetLowStockItems(int maximumQuantity)
    {
        if (maximumQuantity < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(maximumQuantity), "Maximum quantity cannot be negative.");
        }

        List<InventoryItem> lowStockItems = new();

        foreach (InventoryItem item in items)
        {
            if (item.Quantity <= maximumQuantity)
            {
                lowStockItems.Add(item);
            }
        }

        return lowStockItems;
    }

    public decimal CalculateTotalInventoryValue()
    {
        decimal totalValue = 0;

        foreach (InventoryItem item in items)
        {
            totalValue += item.CalculateStockValue();
        }

        return totalValue;
    }

    public void Clear()
    {
        items.Clear();
    }
}
