from main import Solution


def to_roman(num):
    """Builds the numeral for a number, so every answer can be checked"""
    symbols = [
        (1000, "M"), (900, "CM"), (500, "D"), (400, "CD"),
        (100, "C"), (90, "XC"), (50, "L"), (40, "XL"),
        (10, "X"), (9, "IX"), (5, "V"), (4, "IV"), (1, "I"),
    ]
    out = ""
    for value, symbol in symbols:
        while num >= value:
            out += symbol
            num -= value
    return out


def test_examples():
    test = Solution()
    assert test.romanToInt("III") == 3
    assert test.romanToInt("V") == 5
    assert test.romanToInt("LVIII") == 58
    assert test.romanToInt("MCMXCIV") == 1994


def test_every_numeral():
    # 1 to 3999 is every input LeetCode allows
    test = Solution()
    for num in range(1, 4000):
        numeral = to_roman(num)
        assert test.romanToInt(numeral) == num, numeral
