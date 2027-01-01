from main import Solution
from tree import make_tree, tree_values


def test_examples():
    test = Solution()
    assert tree_values(test.pruneTree(make_tree([1, None, 0, 0, 1]))) == [1, None, 0, None, 1]
    assert tree_values(test.pruneTree(make_tree([1, 0, 1, 0, 0, 0, 1]))) == [1, None, 1, None, 1]
    assert tree_values(test.pruneTree(make_tree([1, 1, 0, 1, 1, 0, 1, 0]))) == [1, 1, 0, 1, 1, None, 1]


def test_edges():
    test = Solution()
    assert tree_values(test.pruneTree(make_tree([0]))) == []  # Nothing is left
    assert tree_values(test.pruneTree(make_tree([0, 0, 0]))) == []
    assert tree_values(test.pruneTree(make_tree([1]))) == [1]
    assert tree_values(test.pruneTree(make_tree([0, None, 1]))) == [0, None, 1]


def test_more_edges():
    test = Solution()
    assert tree_values(test.pruneTree(make_tree([1, 0, 0, 0, 0, 0, 0]))) == [1]
    assert tree_values(test.pruneTree(make_tree([0, 0, 0, 0, 1]))) == [0, 0, None, None, 1]  # The 1 keeps its parents


def test_biggest():
    test = Solution()
    # 200 nodes in one long chain, the most LeetCode allows
    values = [1]
    for i in range(1, 200):
        values += [None, 1 if i == 0 else 0]
    assert tree_values(test.pruneTree(make_tree(values))) == [1]


def test_biggest_kept():
    test = Solution()
    # The 1 at the end keeps everything
    values = [0]
    for i in range(1, 200):
        values += [None, 1 if i == 199 else 0]
    expected = [0]
    for i in range(1, 200):
        expected += [None, 1 if i == 199 else 0]
    assert tree_values(test.pruneTree(make_tree(values))) == expected
