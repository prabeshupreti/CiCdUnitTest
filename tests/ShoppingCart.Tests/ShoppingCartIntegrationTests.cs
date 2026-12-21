using Microsoft.VisualStudio.TestTools.UnitTesting;
using ShoppingCart;
using ShoppingCartType = ShoppingCart.ShoppingCart;

namespace ShoppingCart.Tests;

[TestClass]
public class ShoppingCartIntegrationTests
{
    [TestMethod]
    public void ProductCartItemAndCartWorkTogether()
    {
        Product notebook = new(1, "Notebook", 5.99m);
        Product backpack = new(2, "Backpack", 24.99m);
        ShoppingCartType cart = new();

        cart.AddProduct(notebook, 2);
        cart.AddProduct(backpack, 1);

        Assert.AreEqual(2, cart.GetAllItems().Count);
        Assert.AreEqual(36.97m, cart.CalculateSubtotal());
        Assert.AreEqual(33.273m, cart.CalculateFinalTotal(10));
    }

    [TestMethod]
    public void CartCanBeUpdatedAndRecalculatedAsOneWorkflow()
    {
        ShoppingCartType cart = new();
        Product product = new(1, "Notebook", 5m);

        cart.AddProduct(product, 1);
        cart.UpdateProductQuantity(1, 3);
        cart.RemoveProduct(1);

        Assert.AreEqual(0, cart.GetAllItems().Count);
        Assert.AreEqual(0m, cart.CalculateFinalTotal(25));
    }
}
