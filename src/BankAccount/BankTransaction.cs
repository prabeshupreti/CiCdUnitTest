namespace BankAccount;

public class BankTransaction
{
    public BankTransaction(string transactionType, decimal amount, decimal balanceAfterTransaction)
    {
        TransactionType = transactionType;
        Amount = amount;
        BalanceAfterTransaction = balanceAfterTransaction;
    }

    public string TransactionType { get; }

    public decimal Amount { get; }

    public decimal BalanceAfterTransaction { get; }
}
