using BankAccount;

BankAccount.BankAccount account = new("ACC-001", "Demo Customer");
bool isRunning = true;

while (isRunning)
{
    Console.WriteLine("\nBank Account");
    Console.WriteLine("1. Display account");
    Console.WriteLine("2. Deposit");
    Console.WriteLine("3. Withdraw");
    Console.WriteLine("4. Display transactions");
    Console.WriteLine("5. Exit");
    Console.Write("Choose an option: ");

    string choice = Console.ReadLine() ?? string.Empty;

    try
    {
        switch (choice)
        {
            case "1":
                Console.WriteLine($"Account: {account.AccountNumber}, Holder: {account.AccountHolder}, Balance: {account.Balance:C}");
                break;
            case "2":
                account.Deposit(ReadAmount("Deposit amount: "));
                Console.WriteLine("Deposit completed.");
                break;
            case "3":
                account.Withdraw(ReadAmount("Withdrawal amount: "));
                Console.WriteLine("Withdrawal completed.");
                break;
            case "4":
                DisplayTransactions(account.GetTransactions());
                break;
            case "5":
                isRunning = false;
                break;
            default:
                Console.WriteLine("Invalid option.");
                break;
        }
    }
    catch (FormatException)
    {
        Console.WriteLine("Please enter a valid amount.");
    }
    catch (ArgumentException exception)
    {
        Console.WriteLine(exception.Message);
    }
    catch (InvalidOperationException exception)
    {
        Console.WriteLine(exception.Message);
    }
}

static decimal ReadAmount(string prompt)
{
    Console.Write(prompt);
    return decimal.Parse(Console.ReadLine() ?? string.Empty);
}

static void DisplayTransactions(List<BankTransaction> transactions)
{
    if (transactions.Count == 0)
    {
        Console.WriteLine("No transactions found.");
        return;
    }

    foreach (BankTransaction transaction in transactions)
    {
        Console.WriteLine($"{transaction.TransactionType}: {transaction.Amount:C}, Balance: {transaction.BalanceAfterTransaction:C}");
    }
}
