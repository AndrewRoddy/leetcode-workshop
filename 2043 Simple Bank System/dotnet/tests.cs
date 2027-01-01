using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var bank = new Bank([10, 100, 20, 50, 30]);
        Assert.True(bank.Withdraw(3, 10));
        Assert.True(bank.Transfer(5, 1, 20));
        Assert.True(bank.Deposit(5, 20));
        Assert.False(bank.Transfer(3, 4, 15));
        Assert.False(bank.Withdraw(10, 50));
    }

    [Fact]
    public void FailedTransferChangesNothing()
    {
        var bank = new Bank([5, 0]);
        Assert.False(bank.Transfer(1, 3, 5));
        Assert.True(bank.Withdraw(1, 5)); // Still has all 5
        Assert.False(bank.Withdraw(1, 1));
        Assert.True(bank.Withdraw(1, 0));
    }

    [Fact]
    public void HugeAmounts()
    {
        var bank = new Bank([1000000000000]);
        Assert.True(bank.Deposit(1, 1000000000000));
        Assert.True(bank.Withdraw(1, 2000000000000));
        Assert.False(bank.Withdraw(1, 1));
    }

    [Fact]
    public void SameAccount()
    {
        var bank = new Bank([10, 100]);
        Assert.True(bank.Transfer(1, 1, 10)); // To itself, so nothing changes
        Assert.False(bank.Withdraw(1, 11));
        Assert.True(bank.Withdraw(1, 10));
        Assert.False(bank.Transfer(1, 1, 1)); // Empty now
    }

    [Fact]
    public void MissingAccounts()
    {
        var bank = new Bank([10, 100]);
        Assert.False(bank.Deposit(3, 5)); // Just past the last account
        Assert.False(bank.Transfer(3, 1, 0));
        Assert.False(bank.Transfer(1, 2, 11));
        Assert.False(bank.Withdraw(2, 101)); // The failed transfer didn't add anything
        Assert.True(bank.Withdraw(2, 100)); // The last account
    }
}
