import sys

from main import Solution

sys.setrecursionlimit(100000)  # Python stops at 1000 by default, but LeetCode allows more


def test_examples():
    test = Solution()
    assert test.countComponents(5, [[0, 1], [1, 2], [3, 4]]) == 2
    assert test.countComponents(5, [[0, 1], [1, 2], [2, 3], [3, 4]]) == 1


def test_edges():
    test = Solution()
    assert test.countComponents(4, [[2, 3]]) == 3
    assert test.countComponents(3, [[0, 1], [0, 2], [1, 2]]) == 1  # A loop
    assert test.countComponents(4, [[0, 1], [2, 3], [1, 2]]) == 1  # The last edge joins two groups


def test_more_edges():
    test = Solution()
    assert test.countComponents(6, [[0, 1], [2, 3], [4, 5]]) == 3
    assert test.countComponents(5, [[0, 4], [1, 2], [2, 4]]) == 2  # 3 is on its own


def test_biggest():
    test = Solution()
    # 2000 nodes, the most LeetCode allows, in pairs
    edges = [[i * 2, i * 2 + 1] for i in range(1000)]
    assert test.countComponents(2000, edges) == 1000


def test_long_line():
    test = Solution()
    edges = [[i, i + 1] for i in range(999)]
    assert test.countComponents(1000, edges) == 1
