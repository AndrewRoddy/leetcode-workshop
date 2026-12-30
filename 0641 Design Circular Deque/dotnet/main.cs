public class MyCircularDeque
{
    public MyCircularDeque(int k)
    {
        // code here
    }

    public bool InsertFront(int value)
    {
        // code here
        return false;
    }

    public bool InsertLast(int value)
    {
        // code here
        return false;
    }

    public bool DeleteFront()
    {
        // code here
        return false;
    }

    public bool DeleteLast()
    {
        // code here
        return false;
    }

    public int GetFront()
    {
        // code here
        return 0;
    }

    public int GetRear()
    {
        // code here
        return 0;
    }

    public bool IsEmpty()
    {
        // code here
        return false;
    }

    public bool IsFull()
    {
        // code here
        return false;
    }
}

public class Program
{
    public static void Main()
    {
        var deque = new MyCircularDeque(3);
        Console.WriteLine(deque.InsertLast(1));
        Console.WriteLine(deque.InsertLast(2));
        Console.WriteLine(deque.InsertFront(3));
        Console.WriteLine(deque.InsertFront(4));
        Console.WriteLine(deque.GetRear());
        Console.WriteLine(deque.IsFull());
        Console.WriteLine(deque.DeleteLast());
        Console.WriteLine(deque.InsertFront(4));
        Console.WriteLine(deque.GetFront());
    }
}
