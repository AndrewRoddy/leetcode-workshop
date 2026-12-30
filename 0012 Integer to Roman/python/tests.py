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
