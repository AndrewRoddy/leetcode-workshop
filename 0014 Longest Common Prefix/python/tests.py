from main import Solution


def test_examples():
    test = Solution()
    assert test.longestCommonPrefix(["flower", "flow", "flight"]) == "fl"
    assert test.longestCommonPrefix(["dog", "racecar", "car"]) == ""


def test_edges():
    test = Solution()
    assert test.longestCommonPrefix(["alone"]) == "alone"
    assert test.longestCommonPrefix(["", "b"]) == ""
    assert test.longestCommonPrefix(["ab", "a"]) == "a"  # The whole second string
    assert test.longestCommonPrefix(["same", "same", "same"]) == "same"
    assert test.longestCommonPrefix(["cir", "car"]) == "c"


def test_more_edges():
    test = Solution()
    assert test.longestCommonPrefix(["xab", "yab"]) == ""  # They share an end, not a start
    assert test.longestCommonPrefix(["abcd", "ab", "abce"]) == "ab"
    assert test.longestCommonPrefix(["abab", "aba", "abc"]) == "ab"
    assert test.longestCommonPrefix(["flower", "flower", "flowed"]) == "flowe"
    assert test.longestCommonPrefix(["a", ""]) == ""
