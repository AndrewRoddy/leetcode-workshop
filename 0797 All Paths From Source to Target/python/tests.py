from main import Solution


def test_examples():
    test = Solution()
    assert sorted(test.allPathsSourceTarget([[1, 2], [3], [3], []])) == sorted([[0, 1, 3], [0, 2, 3]])
    assert sorted(test.allPathsSourceTarget([[4, 3, 1], [3, 2, 4], [3], [4], []])) == sorted([[0, 4], [0, 3, 4], [0, 1, 3, 4], [0, 1, 2, 3, 4], [0, 1, 4]])


def test_edges():
    test = Solution()
    assert sorted(test.allPathsSourceTarget([[1], []])) == sorted([[0, 1]])
    assert sorted(test.allPathsSourceTarget([[1], [], []])) == sorted([])  # Can't reach the end
    assert sorted(test.allPathsSourceTarget([[1, 2, 3], [2], [3], []])) == sorted([[0, 1, 2, 3], [0, 2, 3], [0, 3]])


def test_more_edges():
    test = Solution()
    assert sorted(test.allPathsSourceTarget([[2], [], [1]])) == sorted([[0, 2]])  # The path ends at 2, even though 2 leads to 1
    assert sorted(test.allPathsSourceTarget([[2], [2], []])) == sorted([[0, 2]])
    assert sorted(test.allPathsSourceTarget([[1, 2], [3], [3], [4], []])) == sorted([[0, 1, 3, 4], [0, 2, 3, 4]])
