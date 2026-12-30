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
