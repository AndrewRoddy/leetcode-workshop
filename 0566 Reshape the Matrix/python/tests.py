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


def test_more_edges():
    test = Solution()
    assert test.matrixReshape([[1, 2], [3, 4]], 3, 1) == [[1, 2], [3, 4]]  # Too few spots
    assert test.matrixReshape([[1, 2], [3, 4], [5, 6]], 2, 3) == [[1, 2, 3], [4, 5, 6]]


def test_biggest():
    test = Solution()
    # 100 by 100, the most LeetCode allows
    mat = [[(row * 100 + column) % 1000 for column in range(100)] for row in range(100)]
    expected = [[(row * 200 + column) % 1000 for column in range(200)] for row in range(50)]
    assert test.matrixReshape(mat, 50, 200) == expected
