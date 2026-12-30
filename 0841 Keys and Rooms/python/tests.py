from main import Solution


def test_examples():
    test = Solution()
    assert test.canVisitAllRooms([[1], [2], [3], []]) is True
    assert test.canVisitAllRooms([[1, 3], [3, 0, 1], [2], [0]]) is False


def test_edges():
    test = Solution()
    assert test.canVisitAllRooms([[], []]) is False
    assert test.canVisitAllRooms([[1], [0]]) is True
    assert test.canVisitAllRooms([[3], [], [1], [2]]) is True
    assert test.canVisitAllRooms([[1], [0], [3], [2]]) is False  # 2 and 3 only open each other
