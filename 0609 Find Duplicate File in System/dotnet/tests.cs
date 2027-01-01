using Xunit;

public class Tests
{
    // The answer can be in any order, inside and out, so sort before comparing
    private static IEnumerable<string> Sorted<T>(IEnumerable<IEnumerable<T>> groups)
    {
        return groups.Select(group => string.Join(",", group.Order())).Order(StringComparer.Ordinal);
    }

    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(Sorted(new string[][] { ["root/a/2.txt", "root/c/d/4.txt", "root/4.txt"], ["root/a/1.txt", "root/c/3.txt"] }), Sorted(test.FindDuplicate(["root/a 1.txt(abcd) 2.txt(efgh)", "root/c 3.txt(abcd)", "root/c/d 4.txt(efgh)", "root 4.txt(efgh)"])));
        Assert.Equal(Sorted(new string[][] { ["root/a/2.txt", "root/c/d/4.txt"], ["root/a/1.txt", "root/c/3.txt"] }), Sorted(test.FindDuplicate(["root/a 1.txt(abcd) 2.txt(efgh)", "root/c 3.txt(abcd)", "root/c/d 4.txt(efgh)"])));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(Sorted(new string[][] { }), Sorted(test.FindDuplicate(["root 1.txt(a) 2.txt(b)"]))); // No matches
        Assert.Equal(Sorted(new string[][] { ["root/1.txt", "root/2.txt"] }), Sorted(test.FindDuplicate(["root 1.txt(same) 2.txt(same)"]))); // Both in one folder
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(Sorted(new string[][] { }), Sorted(test.FindDuplicate(["a x.txt(1)", "b x.txt(2)"]))); // The same name, but different contents
        Assert.Equal(Sorted(new string[][] { ["a/x.txt", "b/y.txt", "c/z.txt"] }), Sorted(test.FindDuplicate(["a x.txt(1)", "b y.txt(1)", "c z.txt(1)"]))); // Three matches
        Assert.Equal(Sorted(new string[][] { ["a/y.txt", "b/z.txt"] }), Sorted(test.FindDuplicate(["a x.txt(1) y.txt(2)", "b z.txt(2) w.txt(3)"]))); // Only one of them has a match
    }

    [Fact]
    public void Biggest()
    {
        var test = new Solution();
        // 20,000 folders, the most LeetCode allows. Every file has one match
        string[] paths = Enumerable.Range(0, 20000).Select(i => $"d{i} f.txt(c{i % 10000})").ToArray();
        string[][] expected = Enumerable.Range(0, 10000).Select(i => new string[] { $"d{i}/f.txt", $"d{i + 10000}/f.txt" }).ToArray();
        Assert.Equal(Sorted(expected), Sorted(test.FindDuplicate(paths)));
    }
}
