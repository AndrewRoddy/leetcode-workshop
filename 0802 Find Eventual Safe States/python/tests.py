from main import Solution


def test_examples():
    test = Solution()
    assert test.eventualSafeNodes([[1, 2], [2, 3], [5], [0], [5], [], []]) == [2, 4, 5, 6]
    assert test.eventualSafeNodes([[1, 2, 3, 4], [1, 2], [3, 4], [0, 4], []]) == [4]


def test_edges():
    test = Solution()
    assert test.eventualSafeNodes([[]]) == [0]
    assert test.eventualSafeNodes([[0]]) == []  # Leads to itself
    assert test.eventualSafeNodes([[1], [2], []]) == [0, 1, 2]
    assert test.eventualSafeNodes([[1], [0], [0]]) == []  # 2 leads into a loop
