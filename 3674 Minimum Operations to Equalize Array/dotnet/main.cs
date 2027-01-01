public class Solution
{
    public int MinOperations(int[] nums)
    {
        for (int i = 1; i <  nums.Length; ++i) {
            if (nums[i-1] != nums[i]) {
                return 1;
            }
        }
            
        return 0;
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine(new Solution().MinOperations([1, 2]));
        Console.WriteLine(new Solution().MinOperations([5, 5, 5]));
        Console.WriteLine(new Solution().MinOperations([1, 2, 3]));
    }
}
