from main import Solution


def test_examples():
    test = Solution()
    assert test.isSubsequence("abc", "ahbgdc") is True
    assert test.isSubsequence("axc", "ahbgdc") is False


def test_edges():
    test = Solution()
    assert test.isSubsequence("", "abc") is True
    assert test.isSubsequence("a", "") is False
    assert test.isSubsequence("", "") is True
    assert test.isSubsequence("acb", "ahbgdc") is False  # Right letters, wrong order
    assert test.isSubsequence("aa", "a") is False
