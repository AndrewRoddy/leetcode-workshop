from main import Solution


def test_examples():
    test = Solution()
    assert test.findRedundantConnection([[1, 2], [1, 3], [2, 3]]) == [2, 3]
    assert test.findRedundantConnection([[1, 2], [2, 3], [3, 4], [1, 4], [1, 5]]) == [1, 4]


def test_edges():
    test = Solution()
    assert test.findRedundantConnection([[3, 4], [1, 2], [2, 4], [3, 5], [2, 5]]) == [2, 5]
    assert test.findRedundantConnection([[2, 3], [1, 2], [1, 3], [3, 4], [4, 5]]) == [1, 3]  # The loop isn't at the end
