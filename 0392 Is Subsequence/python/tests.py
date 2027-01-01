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


def test_more_edges():
    test = Solution()
    assert test.isSubsequence("aaa", "aabaa") is True
    assert test.isSubsequence("aaaaa", "aabaa") is False  # One a short
    assert test.isSubsequence("b", "abc") is True
    assert test.isSubsequence("abc", "abcd") is True


def test_biggest():
    test = Solution()
    # The longest strings LeetCode allows
    s = "a" * 50 + "b" * 50
    t = "a" * 5000 + "b" * 5000
    assert test.isSubsequence(s, t) is True


def test_biggest_wrong_order():
    test = Solution()
    s = "b" * 50 + "a" * 50
    t = "a" * 5000 + "b" * 5000
    assert test.isSubsequence(s, t) is False
