from main import Solution


def test_examples():
    test = Solution()
    assert test.reconstructQueue([[7, 0], [4, 4], [7, 1], [5, 0], [6, 1], [5, 2]]) == [[5, 0], [7, 0], [5, 2], [6, 1], [4, 4], [7, 1]]
    assert test.reconstructQueue([[6, 0], [5, 0], [4, 0], [3, 2], [2, 2], [1, 4]]) == [[4, 0], [5, 0], [2, 2], [3, 2], [1, 4], [6, 0]]


def test_edges():
    test = Solution()
    assert test.reconstructQueue([[3, 0]]) == [[3, 0]]
    assert test.reconstructQueue([[5, 1], [5, 2], [5, 0]]) == [[5, 0], [5, 1], [5, 2]]  # All the same height
    assert test.reconstructQueue([[1, 0], [2, 0]]) == [[1, 0], [2, 0]]
