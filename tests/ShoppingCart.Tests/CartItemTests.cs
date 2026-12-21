using Microsoft.VisualStudio.TestTools.UnitTesting;
using ShoppingCart;

namespace ShoppingCart.Tests;

[TestClass]
public class CartItemTests
{
    [TestMethod]
    public void CartItemCalculatesTotalPrice()
    {
        CartItem item = new(new Product(1, "Notebook", 5.50m), 3);

        Assert.AreEqual(16.50m, item.CalculateTotalPrice());
    }

    [TestMethod]
    public void UpdateQuantityChangesQuantity()
    {
        CartItem item = new(new Product(1, "Notebook", 5.50m), 1);

        item.UpdateQuantity(4);

        Assert.AreEqual(4, item.Quantity);
    }

    [TestMethod]
    public void NonPositiveQuantityThrowsException()
    {
        Product product = new(1, "Notebook", 5.50m);

        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new CartItem(product, 0));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new CartItem(product, -1));
    }
}
