from main import Solution
from tree import make_tree


def test_examples():
    test = Solution()
    assert test.tree2str(make_tree([1, 2, 3, 4])) == "1(2(4))(3)"
    assert test.tree2str(make_tree([1, 2, 3, None, 4])) == "1(2()(4))(3)"


def test_edges():
    test = Solution()
    assert test.tree2str(make_tree([5])) == "5"
    assert test.tree2str(make_tree([-1, None, -2])) == "-1()(-2)"
    assert test.tree2str(make_tree([1, 2])) == "1(2)"
