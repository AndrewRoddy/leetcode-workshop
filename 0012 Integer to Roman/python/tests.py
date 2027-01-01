from main import Solution


def test_examples():
    test = Solution()
    assert test.intToRoman(3749) == "MMMDCCXLIX"
    assert test.intToRoman(58) == "LVIII"
    assert test.intToRoman(1994) == "MCMXCIV"


def test_edges():
    test = Solution()
    assert test.intToRoman(1) == "I"
    assert test.intToRoman(4) == "IV"
    assert test.intToRoman(10) == "X"
    assert test.intToRoman(444) == "CDXLIV"
    assert test.intToRoman(3000) == "MMM"
    assert test.intToRoman(3888) == "MMMDCCCLXXXVIII"  # The longest one
    assert test.intToRoman(3999) == "MMMCMXCIX"


def test_more_edges():
    test = Solution()
    assert test.intToRoman(9) == "IX"
    assert test.intToRoman(40) == "XL"
    assert test.intToRoman(90) == "XC"
    assert test.intToRoman(400) == "CD"
    assert test.intToRoman(900) == "CM"
    assert test.intToRoman(500) == "D"
    assert test.intToRoman(2025) == "MMXXV"
    assert test.intToRoman(1666) == "MDCLXVI"  # One of each
