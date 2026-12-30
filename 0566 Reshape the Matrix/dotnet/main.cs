using System.Text.Json;

public class Solution
{
    public int[][] MatrixReshape(int[][] mat, int r, int c)
    {
        // code here
        return [];
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine(JsonSerializer.Serialize(new Solution().MatrixReshape([[1, 2], [3, 4]], 1, 4)));
    }
}
