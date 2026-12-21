namespace ShoppingCart;

public class ShoppingCart
{
    private readonly List<CartItem> cartItems = new();

    public void AddProduct(Product product, int quantity)
    {
        CartItem? existingItem = FindItem(product.ProductId);

        if (existingItem is null)
        {
            cartItems.Add(new CartItem(product, quantity));
            return;
        }

        existingItem.UpdateQuantity(existingItem.Quantity + quantity);
    }

    public bool RemoveProduct(int productId)
    {
        CartItem? item = FindItem(productId);

        if (item is null)
        {
            return false;
        }

        cartItems.Remove(item);
        return true;
    }

    public bool UpdateProductQuantity(int productId, int quantity)
    {
        CartItem? item = FindItem(productId);

        if (item is null)
        {
            return false;
        }

        item.UpdateQuantity(quantity);
        return true;
    }

    public decimal CalculateSubtotal()
    {
        decimal subtotal = 0;

        foreach (CartItem item in cartItems)
        {
            subtotal += item.CalculateTotalPrice();
        }

        return subtotal;
    }

    public decimal ApplyDiscountPercentage(decimal discountPercentage)
    {
        if (discountPercentage < 0 || discountPercentage > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(discountPercentage), "Discount must be between 0 and 100.");
        }

        decimal discount = CalculateSubtotal() * discountPercentage / 100;
        return CalculateSubtotal() - discount;
    }

    public decimal CalculateFinalTotal(decimal discountPercentage)
    {
        return ApplyDiscountPercentage(discountPercentage);
    }

    public List<CartItem> GetAllItems()
    {
        return new List<CartItem>(cartItems);
    }

    public void Clear()
    {
        cartItems.Clear();
    }

    private CartItem? FindItem(int productId)
    {
        foreach (CartItem item in cartItems)
        {
            if (item.Product.ProductId == productId)
            {
                return item;
            }
        }

        return null;
    }
}
