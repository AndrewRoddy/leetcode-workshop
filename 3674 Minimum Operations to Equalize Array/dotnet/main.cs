public class Solution
{
    public int MinOperations(int[] nums)
    {
        int total = 0;
        int first = nums[0];
        foreach (var num in nums) {
            if (num != first) {
                total += 1;
            }
        }
            
        return total;
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine(new Solution().MinOperations([1, 2]));
    }
}
