from main import Solution


def test_examples():
    test = Solution()
    assert sorted(test.letterCasePermutation("a1b2")) == sorted(["a1b2", "a1B2", "A1b2", "A1B2"])
    assert sorted(test.letterCasePermutation("3z4")) == sorted(["3z4", "3Z4"])


def test_edges():
    test = Solution()
    assert sorted(test.letterCasePermutation("12345")) == sorted(["12345"])  # No letters
    assert sorted(test.letterCasePermutation("C")) == sorted(["c", "C"])
    assert sorted(test.letterCasePermutation("Ab")) == sorted(["ab", "aB", "Ab", "AB"])


def test_more_edges():
    test = Solution()
    assert sorted(test.letterCasePermutation("Z9z")) == sorted(["Z9Z", "Z9z", "z9Z", "z9z"])
    assert sorted(test.letterCasePermutation("abc")) == sorted(["ABC", "ABc", "AbC", "Abc", "aBC", "aBc", "abC", "abc"])
    assert sorted(test.letterCasePermutation("0")) == sorted(["0"])
