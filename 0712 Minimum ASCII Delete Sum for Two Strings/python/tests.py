from main import Solution


def test_examples():
    test = Solution()
    assert test.minimumDeleteSum("sea", "eat") == 231
    assert test.minimumDeleteSum("delete", "leet") == 403


def test_edges():
    test = Solution()
    assert test.minimumDeleteSum("abc", "abc") == 0
    assert test.minimumDeleteSum("a", "b") == 195  # Nothing in common
    assert test.minimumDeleteSum("ab", "ba") == 194  # Keep the b, it costs more
