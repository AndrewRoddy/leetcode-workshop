from main import Solution


def test_examples():
    test = Solution()
    assert test.getKth(12, 15, 2) == 13
    assert test.getKth(7, 11, 4) == 7


def test_edges():
    test = Solution()
    assert test.getKth(1, 1, 1) == 1
    assert test.getKth(10, 20, 5) == 13
    assert test.getKth(1, 1000, 777) == 570


def test_more_edges():
    test = Solution()
    assert test.getKth(5, 5, 1) == 5
    assert test.getKth(1, 1000, 1) == 1
    assert test.getKth(1, 1000, 1000) == 871  # The highest power
    assert test.getKth(7, 8, 1) == 8
    assert test.getKth(12, 13, 1) == 12  # A tie, so the smaller number goes first
