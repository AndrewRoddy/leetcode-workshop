using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(new int[] { 0, 1, 1, 2, 3, 4 }, test.GetAllElements(Tree.Make([2, 1, 4]), Tree.Make([1, 0, 3])));
        Assert.Equal(new int[] { 1, 1, 8, 8 }, test.GetAllElements(Tree.Make([1, null, 8]), Tree.Make([8, 1])));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(new int[] { }, test.GetAllElements(Tree.Make([]), Tree.Make([])));
        Assert.Equal(new int[] { 1, 5, 7 }, test.GetAllElements(Tree.Make([]), Tree.Make([5, 1, 7])));
        Assert.Equal(new int[] { -10, 0, 10 }, test.GetAllElements(Tree.Make([0, -10, 10]), Tree.Make([])));
        Assert.Equal(new int[] { 1, 2, 3, 4, 5, 6 }, test.GetAllElements(Tree.Make([2, 1, 3]), Tree.Make([5, 4, 6])));
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(new int[] { 0, 0 }, test.GetAllElements(Tree.Make([0]), Tree.Make([0]))); // The same number in both
        Assert.Equal(new int[] { 1, 2, 5, 6, 7, 9 }, test.GetAllElements(Tree.Make([5, 1, 9]), Tree.Make([6, 2, 7])));
    }

    [Fact]
    public void LongChains()
    {
        var test = new Solution();
        // 1000 nodes each. One has the even numbers, the other has the odd ones
        var values1List = new List<int?> { 0 };
        for (int i = 1; i < 1000; i++) values1List.AddRange([null, i * 2]);
        int?[] values1 = values1List.ToArray();
        var values2List = new List<int?> { 1 };
        for (int i = 1; i < 1000; i++) values2List.AddRange([null, i * 2 + 1]);
        int?[] values2 = values2List.ToArray();
        int[] expected = Enumerable.Range(0, 2000).ToArray();
        Assert.Equal(expected, test.GetAllElements(Tree.Make(values1), Tree.Make(values2)));
    }
}
