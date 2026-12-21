using Calculator;
using CalculatorType = Calculator.Calculator;

CalculatorType calculator = new();
CalculatorHistory history = new();
bool isRunning = true;

while (isRunning)
{
    Console.WriteLine("\nCalculator");
    Console.WriteLine("1. Add");
    Console.WriteLine("2. Subtract");
    Console.WriteLine("3. Multiply");
    Console.WriteLine("4. Divide");
    Console.WriteLine("5. Remainder");
    Console.WriteLine("6. Display history");
    Console.WriteLine("7. Clear history");
    Console.WriteLine("8. Exit");
    Console.Write("Choose an option: ");

    string choice = Console.ReadLine() ?? string.Empty;

    try
    {
        switch (choice)
        {
            case "1":
                CalculateAndDisplay("+", calculator.Add(ReadNumber("First number: "), ReadNumber("Second number: ")), history);
                break;
            case "2":
                CalculateAndDisplay("-", calculator.Subtract(ReadNumber("First number: "), ReadNumber("Second number: ")), history);
                break;
            case "3":
                CalculateAndDisplay("*", calculator.Multiply(ReadNumber("First number: "), ReadNumber("Second number: ")), history);
                break;
            case "4":
                CalculateAndDisplay("/", calculator.Divide(ReadNumber("First number: "), ReadNumber("Second number: ")), history);
                break;
            case "5":
                CalculateAndDisplay("%", calculator.Remainder(ReadNumber("First number: "), ReadNumber("Second number: ")), history);
                break;
            case "6":
                DisplayHistory(history);
                break;
            case "7":
                history.Clear();
                Console.WriteLine("History cleared.");
                break;
            case "8":
                isRunning = false;
                break;
            default:
                Console.WriteLine("Invalid option.");
                break;
        }
    }
    catch (FormatException)
    {
        Console.WriteLine("Please enter a valid number.");
    }
    catch (DivideByZeroException exception)
    {
        Console.WriteLine(exception.Message);
    }
}

static double ReadNumber(string prompt)
{
    Console.Write(prompt);
    return double.Parse(Console.ReadLine() ?? string.Empty);
}

static void CalculateAndDisplay(string operation, double result, CalculatorHistory history)
{
    string calculation = $"Result ({operation}): {result}";
    history.AddResult(calculation);
    Console.WriteLine(calculation);
}

static void DisplayHistory(CalculatorHistory history)
{
    List<string> results = history.GetAllResults();

    if (results.Count == 0)
    {
        Console.WriteLine("History is empty.");
        return;
    }

    foreach (string result in results)
    {
        Console.WriteLine(result);
    }
}
