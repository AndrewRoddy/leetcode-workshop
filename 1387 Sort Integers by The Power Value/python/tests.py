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
