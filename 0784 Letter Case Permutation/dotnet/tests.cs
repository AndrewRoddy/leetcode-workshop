using Xunit;

public class Tests
{
    // The answer can be in any order, so sort before comparing
    private static IEnumerable<T> Sorted<T>(IEnumerable<T> items)
    {
        return items.Order();
    }

    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(Sorted(new string[] { "a1b2", "a1B2", "A1b2", "A1B2" }), Sorted(test.LetterCasePermutation("a1b2")));
        Assert.Equal(Sorted(new string[] { "3z4", "3Z4" }), Sorted(test.LetterCasePermutation("3z4")));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(Sorted(new string[] { "12345" }), Sorted(test.LetterCasePermutation("12345"))); // No letters
        Assert.Equal(Sorted(new string[] { "c", "C" }), Sorted(test.LetterCasePermutation("C")));
        Assert.Equal(Sorted(new string[] { "ab", "aB", "Ab", "AB" }), Sorted(test.LetterCasePermutation("Ab")));
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(Sorted(new string[] { "Z9Z", "Z9z", "z9Z", "z9z" }), Sorted(test.LetterCasePermutation("Z9z")));
        Assert.Equal(Sorted(new string[] { "ABC", "ABc", "AbC", "Abc", "aBC", "aBc", "abC", "abc" }), Sorted(test.LetterCasePermutation("abc")));
        Assert.Equal(Sorted(new string[] { "0" }), Sorted(test.LetterCasePermutation("0")));
    }
}
