using InventoryManagement;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace InventoryManagement.Tests;

[TestClass]
public class InventoryManagerTests
{
    [TestMethod]
    public void AddItemStoresItem()
    {
        InventoryManager manager = new();
        InventoryItem item = new(1, "Keyboard", 10, 35m);

        manager.AddItem(item);

        Assert.AreSame(item, manager.FindItemById(1));
    }

    [TestMethod]
    public void DuplicateProductIdThrowsException()
    {
        InventoryManager manager = new();
        manager.AddItem(new InventoryItem(1, "Keyboard", 10, 35m));

        Assert.ThrowsExactly<ArgumentException>(() => manager.AddItem(new InventoryItem(1, "Mouse", 10, 15m)));
    }

    [TestMethod]
    public void RestockAndSellReturnExpectedResults()
    {
        InventoryManager manager = new();
        manager.AddItem(new InventoryItem(1, "Keyboard", 10, 35m));

        Assert.IsTrue(manager.RestockItem(1, 5));
        Assert.AreEqual(15, manager.FindItemById(1)!.Quantity);
        Assert.IsTrue(manager.SellItem(1, 3));
        Assert.AreEqual(12, manager.FindItemById(1)!.Quantity);
        Assert.IsFalse(manager.SellItem(99, 1));
    }

    [TestMethod]
    public void LowStockReturnsItemsAtOrBelowMaximum()
    {
        InventoryManager manager = new();
        manager.AddItem(new InventoryItem(1, "Keyboard", 10, 35m));
        manager.AddItem(new InventoryItem(2, "Mouse", 3, 15m));

        List<InventoryItem> lowStock = manager.GetLowStockItems(3);

        Assert.AreEqual(1, lowStock.Count);
        Assert.AreEqual(2, lowStock[0].ProductId);
    }

    [TestMethod]
    public void TotalInventoryValueIncludesAllItems()
    {
        InventoryManager manager = new();
        manager.AddItem(new InventoryItem(1, "Keyboard", 10, 35m));
        manager.AddItem(new InventoryItem(2, "Mouse", 3, 15m));

        Assert.AreEqual(395m, manager.CalculateTotalInventoryValue());
    }

    [TestMethod]
    public void RemoveAndClearUpdateInventory()
    {
        InventoryManager manager = new();
        manager.AddItem(new InventoryItem(1, "Keyboard", 10, 35m));

        Assert.IsTrue(manager.RemoveItemById(1));
        Assert.IsFalse(manager.RemoveItemById(1));
        manager.AddItem(new InventoryItem(2, "Mouse", 3, 15m));
        manager.Clear();

        Assert.AreEqual(0, manager.GetAllItems().Count);
    }
}
