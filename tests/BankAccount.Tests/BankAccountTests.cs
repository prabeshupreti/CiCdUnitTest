using BankAccount;
using BankAccountType = BankAccount.BankAccount;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BankAccount.Tests;

[TestClass]
public class BankAccountTests
{
    [TestMethod]
    public void ConstructorStoresAccountDetails()
    {
        BankAccountType account = new("ACC-001", "Asha", 100m);

        Assert.AreEqual("ACC-001", account.AccountNumber);
        Assert.AreEqual("Asha", account.AccountHolder);
        Assert.AreEqual(100m, account.Balance);
    }

    [TestMethod]
    public void NegativeOpeningBalanceThrowsException()
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new BankAccountType("ACC-001", "Asha", -1));
    }

    [TestMethod]
    public void DepositIncreasesBalanceAndRecordsTransaction()
    {
        BankAccountType account = new("ACC-001", "Asha", 100m);

        account.Deposit(25m);

        Assert.AreEqual(125m, account.Balance);
        Assert.AreEqual(1, account.GetTransactions().Count);
        Assert.AreEqual("Deposit", account.GetTransactions()[0].TransactionType);
        Assert.AreEqual(125m, account.GetTransactions()[0].BalanceAfterTransaction);
    }

    [TestMethod]
    public void WithdrawDecreasesBalanceAndRecordsTransaction()
    {
        BankAccountType account = new("ACC-001", "Asha", 100m);

        account.Withdraw(25m);

        Assert.AreEqual(75m, account.Balance);
        Assert.AreEqual("Withdrawal", account.GetTransactions()[0].TransactionType);
    }

    [TestMethod]
    public void InvalidAmountThrowsException()
    {
        BankAccountType account = new("ACC-001", "Asha", 100m);

        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => account.Deposit(0));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => account.Withdraw(-1));
    }

    [TestMethod]
    public void WithdrawalAboveBalanceThrowsException()
    {
        BankAccountType account = new("ACC-001", "Asha", 100m);

        Assert.ThrowsExactly<InvalidOperationException>(() => account.Withdraw(101));
        Assert.AreEqual(100m, account.Balance);
    }

    [TestMethod]
    public void TransferToSameAccountThrowsException()
    {
        BankAccountType account = new("ACC-001", "Asha", 100m);

        Assert.ThrowsExactly<ArgumentException>(() => account.TransferTo(account, 10));
    }
}
