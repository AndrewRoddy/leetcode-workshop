from main import Solution


def test_examples():
    test = Solution()
    assert test.countComponents(5, [[0, 1], [1, 2], [3, 4]]) == 2
    assert test.countComponents(5, [[0, 1], [1, 2], [2, 3], [3, 4]]) == 1


def test_edges():
    test = Solution()
    assert test.countComponents(4, [[2, 3]]) == 3
    assert test.countComponents(3, [[0, 1], [0, 2], [1, 2]]) == 1  # A loop
    assert test.countComponents(4, [[0, 1], [2, 3], [1, 2]]) == 1  # The last edge joins two groups
