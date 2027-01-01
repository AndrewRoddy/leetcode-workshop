from main import Solution


def test_examples():
    test = Solution()
    assert test.countVowelStrings(1) == 5
    assert test.countVowelStrings(2) == 15
    assert test.countVowelStrings(33) == 66045


def test_edges():
    test = Solution()
    assert test.countVowelStrings(3) == 35
    assert test.countVowelStrings(50) == 316251  # The largest n


def test_more_edges():
    test = Solution()
    assert test.countVowelStrings(4) == 70
    assert test.countVowelStrings(10) == 1001
    assert test.countVowelStrings(49) == 292825
