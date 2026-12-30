using Xunit;

public class Tests
{
    // Builds the numeral for a number, so every answer can be checked
    private static string ToRoman(int num)
    {
        (int Value, string Symbol)[] symbols =
        [
            (1000, "M"), (900, "CM"), (500, "D"), (400, "CD"),
            (100, "C"), (90, "XC"), (50, "L"), (40, "XL"),
            (10, "X"), (9, "IX"), (5, "V"), (4, "IV"), (1, "I"),
        ];
        string result = "";
        foreach (var (value, symbol) in symbols)
        {
            while (num >= value)
            {
                result += symbol;
                num -= value;
            }
        }
        return result;
    }

    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(3, test.RomanToInt("III"));
        Assert.Equal(5, test.RomanToInt("V"));
        Assert.Equal(58, test.RomanToInt("LVIII"));
        Assert.Equal(1994, test.RomanToInt("MCMXCIV"));
    }

    [Fact]
    public void EveryNumeral()
    {
        // 1 to 3999 is every input LeetCode allows
        var test = new Solution();
        for (int num = 1; num <= 3999; num++)
        {
            string numeral = ToRoman(num);
            int result = test.RomanToInt(numeral);
            Assert.True(result == num, $"{numeral} should be {num}, got {result}");
        }
    }
}
