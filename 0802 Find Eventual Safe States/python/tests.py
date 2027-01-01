import sys

from main import Solution

sys.setrecursionlimit(100000)  # Python stops at 1000 by default, but LeetCode allows more


def test_examples():
    test = Solution()
    assert test.eventualSafeNodes([[1, 2], [2, 3], [5], [0], [5], [], []]) == [2, 4, 5, 6]
    assert test.eventualSafeNodes([[1, 2, 3, 4], [1, 2], [3, 4], [0, 4], []]) == [4]


def test_edges():
    test = Solution()
    assert test.eventualSafeNodes([[]]) == [0]
    assert test.eventualSafeNodes([[0]]) == []  # Leads to itself
    assert test.eventualSafeNodes([[1], [2], []]) == [0, 1, 2]
    assert test.eventualSafeNodes([[1], [0], [0]]) == []  # 2 leads into a loop


def test_more_edges():
    test = Solution()
    assert test.eventualSafeNodes([[1], [1], []]) == [2]
    assert test.eventualSafeNodes([[], [0, 2, 3, 4], [3], [4], []]) == [0, 1, 2, 3, 4]
    assert test.eventualSafeNodes([[1, 2], [], [0]]) == [1]  # One safe way out isn't enough


def test_biggest():
    test = Solution()
    # 10,000 nodes, the most LeetCode allows. They form loops of 100
    graph = [[i - 99 if i % 100 == 99 else i + 1] for i in range(10000)]
    assert test.eventualSafeNodes(graph) == []


def test_self_loop():
    test = Solution()
    # Only the last node leads to itself, and everyone else leads to it
    graph = [[i + 1 if i < 999 else 999] for i in range(1000)]
    assert test.eventualSafeNodes(graph) == []
