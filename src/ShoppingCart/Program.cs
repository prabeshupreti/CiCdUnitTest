using ShoppingCart;

List<Product> products = new()
{
    new Product(1, "Notebook", 5.99m),
    new Product(2, "Pen", 1.50m),
    new Product(3, "Backpack", 24.99m)
};

ShoppingCart.ShoppingCart cart = new();
bool isRunning = true;

while (isRunning)
{
    Console.WriteLine("\nShopping Cart");
    Console.WriteLine("1. Display products");
    Console.WriteLine("2. Add product");
    Console.WriteLine("3. Update product quantity");
    Console.WriteLine("4. Remove product");
    Console.WriteLine("5. Display cart");
    Console.WriteLine("6. Calculate total");
    Console.WriteLine("7. Clear cart");
    Console.WriteLine("8. Exit");
    Console.Write("Choose an option: ");

    string choice = Console.ReadLine() ?? string.Empty;

    try
    {
        switch (choice)
        {
            case "1":
                DisplayProducts(products);
                break;
            case "2":
                AddProductToCart(products, cart);
                break;
            case "3":
                UpdateProductQuantity(cart);
                break;
            case "4":
                RemoveProductFromCart(cart);
                break;
            case "5":
                DisplayCart(cart);
                break;
            case "6":
                CalculateTotal(cart);
                break;
            case "7":
                cart.Clear();
                Console.WriteLine("Cart cleared.");
                break;
            case "8":
                isRunning = false;
                break;
            default:
                Console.WriteLine("Invalid option.");
                break;
        }
    }
    catch (FormatException)
    {
        Console.WriteLine("Please enter a valid number.");
    }
    catch (ArgumentException exception)
    {
        Console.WriteLine(exception.Message);
    }
}

static void DisplayProducts(List<Product> products)
{
    foreach (Product product in products)
    {
        Console.WriteLine($"ID: {product.ProductId}, Name: {product.ProductName}, Price: {product.Price:C}");
    }
}

static void AddProductToCart(List<Product> products, ShoppingCart.ShoppingCart cart)
{
    int productId = ReadInteger("Product ID: ");
    Product? product = FindProduct(products, productId);

    if (product is null)
    {
        Console.WriteLine("Product not found.");
        return;
    }

    int quantity = ReadInteger("Quantity: ");
    cart.AddProduct(product, quantity);
    Console.WriteLine("Product added to cart.");
}

static void UpdateProductQuantity(ShoppingCart.ShoppingCart cart)
{
    int productId = ReadInteger("Product ID: ");
    int quantity = ReadInteger("New quantity: ");
    bool wasUpdated = cart.UpdateProductQuantity(productId, quantity);
    Console.WriteLine(wasUpdated ? "Quantity updated." : "Product is not in the cart.");
}

static void RemoveProductFromCart(ShoppingCart.ShoppingCart cart)
{
    int productId = ReadInteger("Product ID: ");
    bool wasRemoved = cart.RemoveProduct(productId);
    Console.WriteLine(wasRemoved ? "Product removed." : "Product is not in the cart.");
}

static void DisplayCart(ShoppingCart.ShoppingCart cart)
{
    List<CartItem> items = cart.GetAllItems();

    if (items.Count == 0)
    {
        Console.WriteLine("Cart is empty.");
        return;
    }

    foreach (CartItem item in items)
    {
        Console.WriteLine($"{item.Product.ProductName}, Quantity: {item.Quantity}, Total: {item.CalculateTotalPrice():C}");
    }

    Console.WriteLine($"Subtotal: {cart.CalculateSubtotal():C}");
}

static void CalculateTotal(ShoppingCart.ShoppingCart cart)
{
    decimal discountPercentage = ReadDecimal("Discount percentage: ");
    Console.WriteLine($"Subtotal: {cart.CalculateSubtotal():C}");
    Console.WriteLine($"Final total: {cart.CalculateFinalTotal(discountPercentage):C}");
}

static Product? FindProduct(List<Product> products, int productId)
{
    foreach (Product product in products)
    {
        if (product.ProductId == productId)
        {
            return product;
        }
    }

    return null;
}

static int ReadInteger(string prompt)
{
    Console.Write(prompt);
    return int.Parse(Console.ReadLine() ?? string.Empty);
}

static decimal ReadDecimal(string prompt)
{
    Console.Write(prompt);
    return decimal.Parse(Console.ReadLine() ?? string.Empty);
}
