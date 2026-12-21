namespace BankAccount;

public class BankAccount
{
    private readonly List<BankTransaction> transactions = new();

    public BankAccount(string accountNumber, string accountHolder, decimal openingBalance = 0)
    {
        if (openingBalance < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(openingBalance), "Opening balance cannot be negative.");
        }

        AccountNumber = accountNumber;
        AccountHolder = accountHolder;
        Balance = openingBalance;
    }

    public string AccountNumber { get; }

    public string AccountHolder { get; }

    public decimal Balance { get; private set; }

    public void Deposit(decimal amount)
    {
        ValidateAmount(amount);
        Balance += amount;
        transactions.Add(new BankTransaction("Deposit", amount, Balance));
    }

    public void Withdraw(decimal amount)
    {
        ValidateAmount(amount);

        if (amount > Balance)
        {
            throw new InvalidOperationException("Insufficient funds.");
        }

        Balance -= amount;
        transactions.Add(new BankTransaction("Withdrawal", amount, Balance));
    }

    public void TransferTo(BankAccount destinationAccount, decimal amount)
    {
        if (ReferenceEquals(this, destinationAccount))
        {
            throw new ArgumentException("An account cannot transfer money to itself.", nameof(destinationAccount));
        }

        Withdraw(amount);
        destinationAccount.Deposit(amount);
    }

    public List<BankTransaction> GetTransactions()
    {
        return new List<BankTransaction>(transactions);
    }

    private static void ValidateAmount(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be greater than zero.");
        }
    }
}
