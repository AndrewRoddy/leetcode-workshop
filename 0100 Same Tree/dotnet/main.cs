public class Solution
{
    public bool IsSameTree(TreeNode? p, TreeNode? q)
    {
        // code here
        return false;
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine(new Solution().IsSameTree(Tree.Make([1, 2, 3]), Tree.Make([1, 2, 3])));
    }
}
