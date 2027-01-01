using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(new int[][] { [5, 0], [7, 0], [5, 2], [6, 1], [4, 4], [7, 1] }, test.ReconstructQueue([[7, 0], [4, 4], [7, 1], [5, 0], [6, 1], [5, 2]]));
        Assert.Equal(new int[][] { [4, 0], [5, 0], [2, 2], [3, 2], [1, 4], [6, 0] }, test.ReconstructQueue([[6, 0], [5, 0], [4, 0], [3, 2], [2, 2], [1, 4]]));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(new int[][] { [3, 0] }, test.ReconstructQueue([[3, 0]]));
        Assert.Equal(new int[][] { [5, 0], [5, 1], [5, 2] }, test.ReconstructQueue([[5, 1], [5, 2], [5, 0]])); // All the same height
        Assert.Equal(new int[][] { [1, 0], [2, 0] }, test.ReconstructQueue([[1, 0], [2, 0]]));
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(new int[][] { [2, 0], [1, 1] }, test.ReconstructQueue([[2, 0], [1, 1]]));
        Assert.Equal(new int[][] { [3, 0], [6, 0], [7, 0], [5, 2], [3, 4], [5, 3], [6, 2], [2, 7], [9, 0], [1, 9] }, test.ReconstructQueue([[9, 0], [7, 0], [1, 9], [3, 0], [2, 7], [5, 3], [6, 0], [3, 4], [6, 2], [5, 2]]));
    }

    [Fact]
    public void Biggest()
    {
        var test = new Solution();
        // 2000 people, the most LeetCode allows. Nobody has anyone taller in front
        int[][] people = Enumerable.Range(0, 2000).Select(i => new int[] { 2000 - i, 0 }).ToArray();
        int[][] expected = Enumerable.Range(0, 2000).Select(i => new int[] { i + 1, 0 }).ToArray();
        Assert.Equal(expected, test.ReconstructQueue(people));
    }

    [Fact]
    public void BiggestSameHeight()
    {
        var test = new Solution();
        int[][] people = Enumerable.Range(0, 2000).Select(i => new int[] { 5, 1999 - i }).ToArray();
        int[][] expected = Enumerable.Range(0, 2000).Select(i => new int[] { 5, i }).ToArray();
        Assert.Equal(expected, test.ReconstructQueue(people));
    }
}
