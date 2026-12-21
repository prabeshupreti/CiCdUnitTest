namespace Calculator;

public class CalculatorHistory
{
    private readonly List<string> calculationResults = new();

    public void AddResult(string calculationResult)
    {
        calculationResults.Add(calculationResult);
    }

    public List<string> GetAllResults()
    {
        return new List<string>(calculationResults);
    }

    public void Clear()
    {
        calculationResults.Clear();
    }

    public string GetMostRecentResult()
    {
        if (calculationResults.Count == 0)
        {
            throw new InvalidOperationException("Calculation history is empty.");
        }

        return calculationResults[calculationResults.Count - 1];
    }
}
