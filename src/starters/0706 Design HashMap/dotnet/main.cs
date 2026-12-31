public class MyHashMap
{
    public MyHashMap()
    {
        // code here
    }

    public void Put(int key, int value)
    {
        // code here
    }

    public int Get(int key)
    {
        // code here
        return 0;
    }

    public void Remove(int key)
    {
        // code here
    }
}

public class Program
{
    public static void Main()
    {
        var map = new MyHashMap();
        map.Put(1, 1);
        map.Put(2, 2);
        Console.WriteLine(map.Get(1));
        Console.WriteLine(map.Get(3));
        map.Put(2, 1);
        Console.WriteLine(map.Get(2));
        map.Remove(2);
        Console.WriteLine(map.Get(2));
    }
}
