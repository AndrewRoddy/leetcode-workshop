from main import Solution


def test_examples():
    test = Solution()
    assert test.minPathSum([[1, 3, 1], [1, 5, 1], [4, 2, 1]]) == 7
    assert test.minPathSum([[1, 2, 3], [4, 5, 6]]) == 12


def test_edges():
    test = Solution()
    assert test.minPathSum([[5]]) == 5
    assert test.minPathSum([[1, 2, 3]]) == 6  # One row
    assert test.minPathSum([[1], [2], [3]]) == 6  # One column
    assert test.minPathSum([[1, 1, 9], [9, 1, 9], [9, 1, 1]]) == 5
