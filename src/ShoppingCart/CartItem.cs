namespace ShoppingCart;

public class CartItem
{
    public CartItem(Product product, int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be greater than zero.");
        }

        Product = product;
        Quantity = quantity;
    }

    public Product Product { get; }

    public int Quantity { get; private set; }

    public decimal CalculateTotalPrice()
    {
        return Product.Price * Quantity;
    }

    public void UpdateQuantity(int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be greater than zero.");
        }

        Quantity = quantity;
    }
}
