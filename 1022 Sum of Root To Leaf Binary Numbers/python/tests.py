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


def test_big():
    test = Solution()
    # 31 ones in a row is the biggest number that fits in 32 bits
    assert test.sumRootToLeaf(make_tree([1] + [None, 1] * 30)) == 2147483647
    # A full tree of 511 nodes, with 0 on the left and 1 on the right. The leaves are 256 to 511 in binary
    assert test.sumRootToLeaf(make_tree([i % 2 for i in range(1, 512)])) == 98176
