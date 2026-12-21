namespace Calculator;

public class Calculator
{
    public int Add(int firstNumber, int secondNumber)
    {
        return firstNumber + secondNumber;
    }

    public double Add(double firstNumber, double secondNumber)
    {
        return firstNumber + secondNumber;
    }

    public double Subtract(double firstNumber, double secondNumber)
    {
        return firstNumber - secondNumber;
    }

    public double Multiply(double firstNumber, double secondNumber)
    {
        return firstNumber * secondNumber;
    }

    public double Divide(double firstNumber, double secondNumber)
    {
        if (secondNumber == 0)
        {
            throw new DivideByZeroException("Cannot divide by zero.");
        }

        return firstNumber / secondNumber;
    }

    public double Remainder(double firstNumber, double secondNumber)
    {
        if (secondNumber == 0)
        {
            throw new DivideByZeroException("Cannot calculate a remainder with zero.");
        }

        return firstNumber % secondNumber;
    }
}
