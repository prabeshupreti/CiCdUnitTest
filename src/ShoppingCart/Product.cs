namespace ShoppingCart;

public class Product
{
    public Product(int productId, string productName, decimal price)
    {
        if (price < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(price), "Price cannot be negative.");
        }

        ProductId = productId;
        ProductName = productName;
        Price = price;
    }

    public int ProductId { get; }

    public string ProductName { get; }

    public decimal Price { get; }
}
