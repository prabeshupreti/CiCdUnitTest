using BankAccount;
using BankAccountType = BankAccount.BankAccount;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BankAccount.Tests;

[TestClass]
public class BankAccountIntegrationTests
{
    [TestMethod]
    public void TransferUpdatesBothAccountsAndTransactionHistory()
    {
        BankAccountType source = new("ACC-001", "Asha", 200m);
        BankAccountType destination = new("ACC-002", "Bikash", 50m);

        source.TransferTo(destination, 75m);

        Assert.AreEqual(125m, source.Balance);
        Assert.AreEqual(125m, destination.Balance);
        Assert.AreEqual(1, source.GetTransactions().Count);
        Assert.AreEqual(1, destination.GetTransactions().Count);
        Assert.AreEqual("Withdrawal", source.GetTransactions()[0].TransactionType);
        Assert.AreEqual("Deposit", destination.GetTransactions()[0].TransactionType);
    }

    [TestMethod]
    public void DepositWithdrawAndTransferProduceFinalAccountStates()
    {
        BankAccountType first = new("ACC-001", "Asha", 100m);
        BankAccountType second = new("ACC-002", "Bikash", 0m);

        first.Deposit(50m);
        first.Withdraw(25m);
        first.TransferTo(second, 75m);

        Assert.AreEqual(50m, first.Balance);
        Assert.AreEqual(75m, second.Balance);
        Assert.AreEqual(3, first.GetTransactions().Count);
        Assert.AreEqual(1, second.GetTransactions().Count);
    }
}
