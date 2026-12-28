using BankAccountApp;

namespace BankAccountApp.Tests;

public class BankAccountTests
{
    [Fact]
    public void Deposit_ValidAmount_IncreasesBalance()
    {
        // Arrange
        var account = new BankAccount("CHK-001", "Emmanuel", 1000m);

        // Act
        account.Deposit(500m, "Freelance");

        // Assert
        Assert.Equal(1500m, account.Balance);
    }

    [Fact]
    public void Withdraw_MoreThanBalance_ThrowsInvalidOperationException()
    {
        // Arrange
        var account = new BankAccount("CHK-001", "Emmanuel", 500m);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() =>
            account.Withdraw(1000m, "Overdraft attempt"));
    }

    [Fact]
    public void TransferTo_ValidAmount_UpdatesBothBalances()
    {
        // Arrange
        var sender = new BankAccount("CHK-001", "Sender", 2000m);
        var receiver = new BankAccount("SAV-001", "Receiver", 500m);

        // Act
        sender.TransferTo(receiver, 750m, "Savings transfer");

        // Assert
        Assert.Equal(1250m, sender.Balance);
        Assert.Equal(1250m, receiver.Balance);
    }
}
