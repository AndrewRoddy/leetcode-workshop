public class Bank
{
    public Bank(long[] balance)
    {
        // code here
    }

    public bool Transfer(int account1, int account2, long money)
    {
        // code here
        return false;
    }

    public bool Deposit(int account, long money)
    {
        // code here
        return false;
    }

    public bool Withdraw(int account, long money)
    {
        // code here
        return false;
    }
}

public class Program
{
    public static void Main()
    {
        var bank = new Bank([10, 100, 20, 50, 30]);
        Console.WriteLine(bank.Withdraw(3, 10));
        Console.WriteLine(bank.Transfer(5, 1, 20));
        Console.WriteLine(bank.Deposit(5, 20));
        Console.WriteLine(bank.Transfer(3, 4, 15));
        Console.WriteLine(bank.Withdraw(10, 50));
    }
}
