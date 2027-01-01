import sys

from main import Solution

sys.setrecursionlimit(100000)  # Python stops at 1000 by default, but LeetCode allows more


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


def test_more_edges():
    test = Solution()
    assert test.canVisitAllRooms([[2], [], [1]]) is True
    assert test.canVisitAllRooms([[1, 2], [], []]) is True
    assert test.canVisitAllRooms([[1], [], [1]]) is False  # Nobody has the key to 2


def test_biggest():
    test = Solution()
    # 1000 rooms, the most LeetCode allows. Each has the key to the next one
    rooms = [[(i + 1) % 1000] for i in range(1000)]
    assert test.canVisitAllRooms(rooms) is True


def test_last_room_locked():
    test = Solution()
    # The keys loop back before reaching the last room
    rooms = [[(i + 1) % 999] for i in range(1000)]
    assert test.canVisitAllRooms(rooms) is False
