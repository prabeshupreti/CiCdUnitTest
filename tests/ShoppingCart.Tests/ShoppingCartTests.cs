using Microsoft.VisualStudio.TestTools.UnitTesting;
using ShoppingCart;
using ShoppingCartType = ShoppingCart.ShoppingCart;

namespace ShoppingCart.Tests;

[TestClass]
public class ShoppingCartTests
{
    [TestMethod]
    public void AddProductCreatesCartItem()
    {
        ShoppingCartType cart = new();
        Product product = new(1, "Notebook", 5.50m);

        cart.AddProduct(product, 2);

        Assert.AreEqual(1, cart.GetAllItems().Count);
        Assert.AreEqual(2, cart.GetAllItems()[0].Quantity);
    }

    [TestMethod]
    public void AddingExistingProductIncreasesQuantity()
    {
        ShoppingCartType cart = new();
        Product product = new(1, "Notebook", 5.50m);

        cart.AddProduct(product, 2);
        cart.AddProduct(product, 3);

        Assert.AreEqual(1, cart.GetAllItems().Count);
        Assert.AreEqual(5, cart.GetAllItems()[0].Quantity);
    }

    [TestMethod]
    public void RemoveAndUpdateReturnExpectedResults()
    {
        ShoppingCartType cart = new();
        cart.AddProduct(new Product(1, "Notebook", 5.50m), 2);

        Assert.IsTrue(cart.UpdateProductQuantity(1, 4));
        Assert.AreEqual(4, cart.GetAllItems()[0].Quantity);
        Assert.IsTrue(cart.RemoveProduct(1));
        Assert.IsFalse(cart.RemoveProduct(1));
        Assert.IsFalse(cart.UpdateProductQuantity(1, 2));
    }

    [TestMethod]
    public void SubtotalAndDiscountAreCalculated()
    {
        ShoppingCartType cart = new();
        cart.AddProduct(new Product(1, "Notebook", 5.50m), 2);
        cart.AddProduct(new Product(2, "Pen", 1.50m), 1);

        Assert.AreEqual(12.50m, cart.CalculateSubtotal());
        Assert.AreEqual(10m, cart.CalculateFinalTotal(20));
    }

    [TestMethod]
    public void InvalidDiscountThrowsException()
    {
        ShoppingCartType cart = new();

        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => cart.CalculateFinalTotal(-1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => cart.CalculateFinalTotal(101));
    }

    [TestMethod]
    public void ClearRemovesAllItems()
    {
        ShoppingCartType cart = new();
        cart.AddProduct(new Product(1, "Notebook", 5.50m), 1);

        cart.Clear();

        Assert.AreEqual(0, cart.GetAllItems().Count);
        Assert.AreEqual(0m, cart.CalculateSubtotal());
    }
}
