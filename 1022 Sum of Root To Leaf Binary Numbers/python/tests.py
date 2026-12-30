from main import Solution
from tree import make_tree


def test_examples():
    test = Solution()
    assert test.sumRootToLeaf(make_tree([1, 0, 1, 0, 1, 0, 1])) == 22
    assert test.sumRootToLeaf(make_tree([0])) == 0


def test_edges():
    test = Solution()
    assert test.sumRootToLeaf(make_tree([1])) == 1
    assert test.sumRootToLeaf(make_tree([1, 1])) == 3  # Only one leaf
    assert test.sumRootToLeaf(make_tree([1, None, 0])) == 2
    assert test.sumRootToLeaf(make_tree([0, 1, 0, None, 1])) == 3  # Starts with a 0
