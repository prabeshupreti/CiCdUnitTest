namespace InventoryManagement;

public class InventoryItem
{
    public InventoryItem(int productId, string productName, int quantity, decimal unitPrice)
    {
        if (quantity < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity cannot be negative.");
        }

        if (unitPrice < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(unitPrice), "Unit price cannot be negative.");
        }

        ProductId = productId;
        ProductName = productName;
        Quantity = quantity;
        UnitPrice = unitPrice;
    }

    public int ProductId { get; }

    public string ProductName { get; }

    public int Quantity { get; private set; }

    public decimal UnitPrice { get; }

    public void IncreaseStock(int quantity)
    {
        ValidateQuantity(quantity);
        Quantity += quantity;
    }

    public void DecreaseStock(int quantity)
    {
        ValidateQuantity(quantity);

        if (quantity > Quantity)
        {
            throw new InvalidOperationException("There is not enough stock.");
        }

        Quantity -= quantity;
    }

    public decimal CalculateStockValue()
    {
        return Quantity * UnitPrice;
    }

    private static void ValidateQuantity(int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be greater than zero.");
        }
    }
}
