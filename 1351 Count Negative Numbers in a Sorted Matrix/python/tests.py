from main import Solution


def test_examples():
    test = Solution()
    assert test.countNegatives([[4, 3, 2, -1], [3, 2, 1, -1], [1, 1, -1, -2], [-1, -1, -2, -3]]) == 8
    assert test.countNegatives([[3, 2], [1, 0]]) == 0


def test_edges():
    test = Solution()
    assert test.countNegatives([[-1]]) == 1
    assert test.countNegatives([[0]]) == 0
    assert test.countNegatives([[5, 1, 0, -5]]) == 1  # One row
    assert test.countNegatives([[2], [-1], [-1]]) == 2  # One column
    assert test.countNegatives([[-1, -2], [-3, -4]]) == 4
