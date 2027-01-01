from main import MyCircularDeque


def test_examples():
    deque = MyCircularDeque(3)
    assert deque.insertLast(1) is True
    assert deque.insertLast(2) is True
    assert deque.insertFront(3) is True
    assert deque.insertFront(4) is False
    assert deque.getRear() == 2
    assert deque.isFull() is True
    assert deque.deleteLast() is True
    assert deque.insertFront(4) is True
    assert deque.getFront() == 4


def test_empty():
    deque = MyCircularDeque(2)
    assert deque.isEmpty() is True
    assert deque.isFull() is False
    assert deque.getFront() == -1
    assert deque.getRear() == -1
    assert deque.deleteFront() is False
    assert deque.deleteLast() is False


def test_wraps_around():
    deque = MyCircularDeque(2)
    assert deque.insertLast(1) is True
    assert deque.insertLast(2) is True
    assert deque.deleteFront() is True
    assert deque.insertLast(3) is True
    assert deque.getFront() == 2
    assert deque.getRear() == 3
    assert deque.insertLast(4) is False
    assert deque.deleteFront() is True
    assert deque.deleteFront() is True
    assert deque.isEmpty() is True


def test_room_for_one():
    deque = MyCircularDeque(1)
    assert deque.insertFront(0) is True
    assert deque.getFront() == 0
    assert deque.getRear() == 0  # The same one
    assert deque.isFull() is True
    assert deque.insertLast(4) is False
    assert deque.deleteLast() is True
    assert deque.insertLast(7) is True
    assert deque.getFront() == 7


def test_front_wraps_around():
    deque = MyCircularDeque(3)
    assert deque.insertFront(1) is True
    assert deque.insertFront(2) is True
    assert deque.insertLast(3) is True
    assert deque.getFront() == 2
    assert deque.getRear() == 3
    assert deque.deleteFront() is True
    assert deque.getFront() == 1
    assert deque.deleteLast() is True
    assert deque.getRear() == 1
    assert deque.insertFront(4) is True
    assert deque.insertFront(5) is True
    assert deque.isFull() is True
    assert deque.getFront() == 5
    assert deque.getRear() == 1


def test_biggest():
    # Room for 1000, the most LeetCode allows. Then the first 300 move to the back
    deque = MyCircularDeque(1000)
    for i in range(1000):
        assert deque.insertLast(i) is True
    assert deque.isFull() is True
    for i in range(300):
        assert deque.getFront() == i
        assert deque.deleteFront() is True
        assert deque.insertLast(i) is True
    assert deque.getFront() == 300
    assert deque.getRear() == 299
