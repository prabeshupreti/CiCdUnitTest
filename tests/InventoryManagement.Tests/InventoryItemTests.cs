using InventoryManagement;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace InventoryManagement.Tests;

[TestClass]
public class InventoryItemTests
{
    [TestMethod]
    public void InventoryItemStoresValues()
    {
        InventoryItem item = new(1, "Keyboard", 10, 35m);

        Assert.AreEqual(1, item.ProductId);
        Assert.AreEqual("Keyboard", item.ProductName);
        Assert.AreEqual(10, item.Quantity);
        Assert.AreEqual(35m, item.UnitPrice);
    }

    [TestMethod]
    public void NegativeQuantityOrPriceThrowsException()
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new InventoryItem(1, "Keyboard", -1, 35m));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new InventoryItem(1, "Keyboard", 1, -1));
    }

    [TestMethod]
    public void IncreaseAndDecreaseStockChangeQuantity()
    {
        InventoryItem item = new(1, "Keyboard", 10, 35m);

        item.IncreaseStock(5);
        item.DecreaseStock(3);

        Assert.AreEqual(12, item.Quantity);
    }

    [TestMethod]
    public void StockValueUsesQuantityAndUnitPrice()
    {
        InventoryItem item = new(1, "Keyboard", 10, 35m);

        Assert.AreEqual(350m, item.CalculateStockValue());
    }

    [TestMethod]
    public void InvalidStockOperationsThrowException()
    {
        InventoryItem item = new(1, "Keyboard", 10, 35m);

        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => item.IncreaseStock(0));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => item.DecreaseStock(-1));
        Assert.ThrowsExactly<InvalidOperationException>(() => item.DecreaseStock(11));
    }
}
