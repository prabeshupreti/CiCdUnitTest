using InventoryManagement;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace InventoryManagement.Tests;

[TestClass]
public class InventoryManagementIntegrationTests
{
    [TestMethod]
    public void RestockingAndSellingUpdateInventoryValueAndLowStockResults()
    {
        InventoryManager manager = new();
        manager.AddItem(new InventoryItem(1, "Keyboard", 10, 35m));
        manager.AddItem(new InventoryItem(2, "Mouse", 3, 15m));

        manager.SellItem(1, 8);
        manager.RestockItem(2, 2);

        Assert.AreEqual(2, manager.FindItemById(1)!.Quantity);
        Assert.AreEqual(5, manager.FindItemById(2)!.Quantity);
        Assert.AreEqual(145m, manager.CalculateTotalInventoryValue());
        Assert.AreEqual(2, manager.GetLowStockItems(5).Count);
    }

    [TestMethod]
    public void InventoryItemsCanBeManagedAsOneCollection()
    {
        InventoryManager manager = new();
        manager.AddItem(new InventoryItem(1, "Keyboard", 10, 35m));
        manager.AddItem(new InventoryItem(2, "Mouse", 3, 15m));

        manager.SellItem(2, 3);

        Assert.AreEqual(2, manager.GetAllItems().Count);
        Assert.AreEqual(350m, manager.CalculateTotalInventoryValue());
        Assert.AreEqual(1, manager.GetLowStockItems(0).Count);
        Assert.AreEqual(2, manager.GetLowStockItems(0)[0].ProductId);
    }
}
