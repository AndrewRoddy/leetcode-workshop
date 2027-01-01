from main import Solution
from tree import make_tree


def test_examples():
    test = Solution()
    assert test.sumNumbers(make_tree([1, 2, 3])) == 25
    assert test.sumNumbers(make_tree([4, 9, 0, 5, 1])) == 1026


def test_edges():
    test = Solution()
    assert test.sumNumbers(make_tree([0])) == 0
    assert test.sumNumbers(make_tree([7])) == 7
    assert test.sumNumbers(make_tree([0, 1])) == 1  # Starts with a 0
    assert test.sumNumbers(make_tree([1, 2, None, 3, None, 4])) == 1234


def test_more_edges():
    test = Solution()
    assert test.sumNumbers(make_tree([1, 0])) == 10
    assert test.sumNumbers(make_tree([1, 0, 0])) == 20
    assert test.sumNumbers(make_tree([1, None, 5, 9])) == 159
    assert test.sumNumbers(make_tree([0, 0, 0])) == 0


def test_long_chain():
    test = Solution()
    values = [1]
    for i in range(1, 9):
        values += [None, i + 1]
    assert test.sumNumbers(make_tree(values)) == 123456789


def test_full_tree():
    test = Solution()
    # 32 leaves, and each one makes 111111
    values = [1 for i in range(63)]
    assert test.sumNumbers(make_tree(values)) == 3555552
