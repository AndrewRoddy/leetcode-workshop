public class Solution
{
    public bool LeafSimilar(TreeNode? root1, TreeNode? root2)
    {
        // code here
        return false;
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine(new Solution().LeafSimilar(Tree.Make([3, 5, 1, 6, 2, 9, 8, null, null, 7, 4]), Tree.Make([3, 5, 1, 6, 7, 4, 2, null, null, null, null, null, null, 9, 8])));
    }
}
