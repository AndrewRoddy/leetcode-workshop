import sys

from main import Solution

sys.setrecursionlimit(100000)  # Python stops at 1000 by default, but LeetCode allows more


def test_examples():
    test = Solution()
    assert test.minimumDeleteSum("sea", "eat") == 231
    assert test.minimumDeleteSum("delete", "leet") == 403


def test_edges():
    test = Solution()
    assert test.minimumDeleteSum("abc", "abc") == 0
    assert test.minimumDeleteSum("a", "b") == 195  # Nothing in common
    assert test.minimumDeleteSum("ab", "ba") == 194  # Keep the b, it costs more


def test_more_edges():
    test = Solution()
    assert test.minimumDeleteSum("a", "aa") == 97
    assert test.minimumDeleteSum("abcd", "dcba") == 588  # Keep the d, it costs the most
    assert test.minimumDeleteSum("ccaccjp", "fwosarcwge") == 1399


def test_big():
    test = Solution()
    # 500 letters each, with nothing in common. Too slow without saving earlier answers
    # LeetCode allows 1000, but that can crash recursive Python solutions on Windows
    s1 = "a" * 500
    s2 = "b" * 500
    assert test.minimumDeleteSum(s1, s2) == 97500


def test_big_shared():
    test = Solution()
    # Every a is shared, and nothing else is
    s1 = "ab" * 250
    s2 = "ac" * 250
    assert test.minimumDeleteSum(s1, s2) == 49250
