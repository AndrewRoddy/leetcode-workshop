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
}
