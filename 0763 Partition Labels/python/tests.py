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
