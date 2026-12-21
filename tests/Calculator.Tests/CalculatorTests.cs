using Calculator;
using CalculatorType = Calculator.Calculator;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Calculator.Tests;

[TestClass]
public class CalculatorTests
{
    private CalculatorType calculator = null!;

    [TestInitialize]
    public void SetUp()
    {
        calculator = new CalculatorType();
    }

    [TestMethod]
    public void AddIntegersReturnsSum()
    {
        Assert.AreEqual(8, calculator.Add(3, 5));
    }

    [TestMethod]
    public void AddDecimalValuesReturnsSum()
    {
        Assert.AreEqual(7.5, calculator.Add(3.25, 4.25), 0.0001);
    }

    [TestMethod]
    public void SubtractReturnsDifference()
    {
        Assert.AreEqual(4, calculator.Subtract(10, 6), 0.0001);
    }

    [TestMethod]
    public void MultiplyReturnsProduct()
    {
        Assert.AreEqual(-12, calculator.Multiply(4, -3), 0.0001);
    }

    [TestMethod]
    public void DivideReturnsQuotient()
    {
        Assert.AreEqual(2.5, calculator.Divide(10, 4), 0.0001);
    }

    [TestMethod]
    public void DivideByZeroThrowsException()
    {
        Assert.ThrowsExactly<DivideByZeroException>(() => calculator.Divide(10, 0));
    }

    [TestMethod]
    public void RemainderReturnsRemainder()
    {
        Assert.AreEqual(1, calculator.Remainder(10, 3), 0.0001);
    }

    [TestMethod]
    public void RemainderByZeroThrowsException()
    {
        Assert.ThrowsExactly<DivideByZeroException>(() => calculator.Remainder(10, 0));
    }
}
