using Calculator;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Calculator.Tests;

[TestClass]
public class CalculatorHistoryTests
{
    [TestMethod]
    public void NewHistoryIsEmpty()
    {
        CalculatorHistory history = new();

        Assert.AreEqual(0, history.GetAllResults().Count);
    }

    [TestMethod]
    public void AddResultStoresResult()
    {
        CalculatorHistory history = new();

        history.AddResult("Result: 8");

        Assert.AreEqual(1, history.GetAllResults().Count);
        Assert.AreEqual("Result: 8", history.GetMostRecentResult());
    }

    [TestMethod]
    public void ResultsKeepInsertionOrder()
    {
        CalculatorHistory history = new();

        history.AddResult("First");
        history.AddResult("Second");

        List<string> results = history.GetAllResults();
        Assert.AreEqual("First", results[0]);
        Assert.AreEqual("Second", results[1]);
    }

    [TestMethod]
    public void ClearRemovesAllResults()
    {
        CalculatorHistory history = new();
        history.AddResult("Result");

        history.Clear();

        Assert.AreEqual(0, history.GetAllResults().Count);
    }

    [TestMethod]
    public void EmptyHistoryThrowsWhenGettingMostRecentResult()
    {
        CalculatorHistory history = new();

        Assert.ThrowsExactly<InvalidOperationException>(() => history.GetMostRecentResult());
    }
}
