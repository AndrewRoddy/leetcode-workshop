import sys

from main import Solution

sys.setrecursionlimit(100000)  # Python stops at 1000 by default, but LeetCode allows more


def test_examples():
    test = Solution()
    assert test.findRedundantConnection([[1, 2], [1, 3], [2, 3]]) == [2, 3]
    assert test.findRedundantConnection([[1, 2], [2, 3], [3, 4], [1, 4], [1, 5]]) == [1, 4]


def test_edges():
    test = Solution()
    assert test.findRedundantConnection([[3, 4], [1, 2], [2, 4], [3, 5], [2, 5]]) == [2, 5]
    assert test.findRedundantConnection([[2, 3], [1, 2], [1, 3], [3, 4], [4, 5]]) == [1, 3]  # The loop isn't at the end


def test_more_edges():
    test = Solution()
    assert test.findRedundantConnection([[1, 2], [1, 3], [1, 4], [3, 4], [4, 5]]) == [3, 4]
    assert test.findRedundantConnection([[1, 4], [3, 4], [1, 3], [1, 2], [4, 5]]) == [1, 3]
    assert test.findRedundantConnection([[2, 3], [2, 5], [1, 5], [2, 4], [1, 4]]) == [1, 4]


def test_biggest():
    test = Solution()
    # 1000 nodes in one big loop, the most LeetCode allows
    edges = [[i + 1 if i < 999 else 1, i + 2 if i < 999 else 1000] for i in range(1000)]
    assert test.findRedundantConnection(edges) == [1, 1000]
