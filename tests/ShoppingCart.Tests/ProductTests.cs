using Microsoft.VisualStudio.TestTools.UnitTesting;
using ShoppingCart;

namespace ShoppingCart.Tests;

[TestClass]
public class ProductTests
{
    [TestMethod]
    public void ProductStoresValues()
    {
        Product product = new(1, "Notebook", 5.99m);

        Assert.AreEqual(1, product.ProductId);
        Assert.AreEqual("Notebook", product.ProductName);
        Assert.AreEqual(5.99m, product.Price);
    }

    [TestMethod]
    public void NegativePriceThrowsException()
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Product(1, "Notebook", -1));
    }
}
