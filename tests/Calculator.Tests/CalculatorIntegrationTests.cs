using Calculator;
using CalculatorType = Calculator.Calculator;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Calculator.Tests;

[TestClass]
public class CalculatorIntegrationTests
{
    [TestMethod]
    public void CalculationCanBeStoredAndRetrievedFromHistory()
    {
        CalculatorType calculator = new();
        CalculatorHistory history = new();

        double result = calculator.Add(12, 8);
        history.AddResult($"12 + 8 = {result}");

        Assert.AreEqual(20, result, 0.0001);
        Assert.AreEqual("12 + 8 = 20", history.GetMostRecentResult());
    }

    [TestMethod]
    public void MultipleCalculationsCanBeRecordedAndClearedTogether()
    {
        CalculatorType calculator = new();
        CalculatorHistory history = new();

        history.AddResult(calculator.Multiply(3, 4).ToString());
        history.AddResult(calculator.Subtract(10, 2).ToString());
        history.Clear();

        Assert.AreEqual(0, history.GetAllResults().Count);
    }
}
