from main import Solution


def test_examples():
    test = Solution()
    assert test.matrixReshape([[1, 2], [3, 4]], 1, 4) == [[1, 2, 3, 4]]
    assert test.matrixReshape([[1, 2], [3, 4]], 2, 4) == [[1, 2], [3, 4]]


def test_edges():
    test = Solution()
    assert test.matrixReshape([[1, 2], [3, 4]], 4, 1) == [[1], [2], [3], [4]]
    assert test.matrixReshape([[1, 2, 3], [4, 5, 6]], 3, 2) == [[1, 2], [3, 4], [5, 6]]
    assert test.matrixReshape([[7]], 1, 1) == [[7]]
    assert test.matrixReshape([[1, 2, 3]], 1, 2) == [[1, 2, 3]]  # Too many numbers
