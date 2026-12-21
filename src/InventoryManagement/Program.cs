using InventoryManagement;

InventoryManager inventory = new();
inventory.AddItem(new InventoryItem(1, "Keyboard", 10, 35.00m));
inventory.AddItem(new InventoryItem(2, "Mouse", 20, 15.00m));
inventory.AddItem(new InventoryItem(3, "Monitor", 5, 180.00m));
bool isRunning = true;

while (isRunning)
{
    Console.WriteLine("\nInventory Management");
    Console.WriteLine("1. Display inventory");
    Console.WriteLine("2. Restock item");
    Console.WriteLine("3. Sell item");
    Console.WriteLine("4. Display low-stock items");
    Console.WriteLine("5. Display inventory value");
    Console.WriteLine("6. Exit");
    Console.Write("Choose an option: ");

    string choice = Console.ReadLine() ?? string.Empty;

    try
    {
        switch (choice)
        {
            case "1":
                DisplayItems(inventory.GetAllItems());
                break;
            case "2":
                UpdateStock(inventory, true);
                break;
            case "3":
                UpdateStock(inventory, false);
                break;
            case "4":
                DisplayItems(inventory.GetLowStockItems(ReadInteger("Maximum quantity: ")));
                break;
            case "5":
                Console.WriteLine($"Inventory value: {inventory.CalculateTotalInventoryValue():C}");
                break;
            case "6":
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
    catch (InvalidOperationException exception)
    {
        Console.WriteLine(exception.Message);
    }
}

static void UpdateStock(InventoryManager inventory, bool restock)
{
    int productId = ReadInteger("Product ID: ");
    int quantity = ReadInteger("Quantity: ");
    bool wasUpdated = restock
        ? inventory.RestockItem(productId, quantity)
        : inventory.SellItem(productId, quantity);

    Console.WriteLine(wasUpdated ? "Inventory updated." : "Product not found.");
}

static void DisplayItems(List<InventoryItem> items)
{
    if (items.Count == 0)
    {
        Console.WriteLine("No inventory items found.");
        return;
    }

    foreach (InventoryItem item in items)
    {
        Console.WriteLine($"ID: {item.ProductId}, Name: {item.ProductName}, Quantity: {item.Quantity}, Unit price: {item.UnitPrice:C}");
    }
}

static int ReadInteger(string prompt)
{
    Console.Write(prompt);
    return int.Parse(Console.ReadLine() ?? string.Empty);
}
