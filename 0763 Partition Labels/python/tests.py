from main import Solution


def test_examples():
    test = Solution()
    assert test.partitionLabels("ababcbacadefegdehijhklij") == [9, 7, 8]
    assert test.partitionLabels("eccbbbbdec") == [10]


def test_edges():
    test = Solution()
    assert test.partitionLabels("a") == [1]
    assert test.partitionLabels("abc") == [1, 1, 1]
    assert test.partitionLabels("aaa") == [3]
    assert test.partitionLabels("caedbdedda") == [1, 9]


def test_more_edges():
    test = Solution()
    assert test.partitionLabels("abcab") == [5]  # The c is inside
    assert test.partitionLabels("aabbcc") == [2, 2, 2]
    assert test.partitionLabels("abacdc") == [3, 3]
    assert test.partitionLabels("qiejxqfnqceocmy") == [13, 1, 1]


def test_biggest():
    test = Solution()
    # 500 letters, the most LeetCode allows
    s = "a" * 250 + "b" * 250
    assert test.partitionLabels(s) == [250, 250]


def test_biggest_one_part():
    test = Solution()
    s = "ab" * 250
    assert test.partitionLabels(s) == [500]
