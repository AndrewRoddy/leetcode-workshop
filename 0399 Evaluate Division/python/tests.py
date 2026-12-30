import pytest

from main import Solution


def test_examples():
    test = Solution()
    assert test.calcEquation([["a", "b"], ["b", "c"]], [2.0, 3.0], [["a", "c"], ["b", "a"], ["a", "e"], ["a", "a"], ["x", "x"]]) == pytest.approx([6.0, 0.5, -1.0, 1.0, -1.0])
    assert test.calcEquation([["a", "b"], ["b", "c"], ["bc", "cd"]], [1.5, 2.5, 5.0], [["a", "c"], ["c", "b"], ["bc", "cd"], ["cd", "bc"]]) == pytest.approx([3.75, 0.4, 5.0, 0.2])
    assert test.calcEquation([["a", "b"]], [0.5], [["a", "b"], ["b", "a"], ["a", "c"], ["x", "y"]]) == pytest.approx([0.5, 2.0, -1.0, -1.0])


def test_edges():
    test = Solution()
    assert test.calcEquation([["a", "b"], ["c", "d"]], [2.0, 4.0], [["a", "d"], ["d", "c"]]) == pytest.approx([-1.0, 0.25])  # Two groups that never meet
    assert test.calcEquation([["a", "b"], ["c", "b"], ["c", "d"]], [2.0, 4.0, 8.0], [["a", "d"], ["d", "a"]]) == pytest.approx([4.0, 0.25])
