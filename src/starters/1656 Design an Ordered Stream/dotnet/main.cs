using System.Text.Json;

public class OrderedStream
{
    public OrderedStream(int n)
    {
        // code here
    }

    public IList<string> Insert(int idKey, string value)
    {
        // code here
        return [];
    }
}

public class Program
{
    public static void Main()
    {
        var stream = new OrderedStream(5);
        Console.WriteLine(JsonSerializer.Serialize(stream.Insert(3, "ccccc")));
        Console.WriteLine(JsonSerializer.Serialize(stream.Insert(1, "aaaaa")));
        Console.WriteLine(JsonSerializer.Serialize(stream.Insert(2, "bbbbb")));
        Console.WriteLine(JsonSerializer.Serialize(stream.Insert(5, "eeeee")));
        Console.WriteLine(JsonSerializer.Serialize(stream.Insert(4, "ddddd")));
    }
}
