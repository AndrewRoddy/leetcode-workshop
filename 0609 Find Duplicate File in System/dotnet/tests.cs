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
}
