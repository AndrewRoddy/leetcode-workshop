def main():
    deque = MyCircularDeque(3)
    print(deque.insertLast(1))
    print(deque.insertLast(2))
    print(deque.insertFront(3))
    print(deque.insertFront(4))
    print(deque.getRear())
    print(deque.isFull())
    print(deque.deleteLast())
    print(deque.insertFront(4))
    print(deque.getFront())


class MyCircularDeque:
    def __init__(self, k):
        """
        :type k: int
        """
        # code here
        pass

    def insertFront(self, value):
        """
        :type value: int
        :rtype: bool
        """
        # code here
        return False

    def insertLast(self, value):
        """
        :type value: int
        :rtype: bool
        """
        # code here
        return False

    def deleteFront(self):
        """
        :rtype: bool
        """
        # code here
        return False

    def deleteLast(self):
        """
        :rtype: bool
        """
        # code here
        return False

    def getFront(self):
        """
        :rtype: int
        """
        # code here
        return 0

    def getRear(self):
        """
        :rtype: int
        """
        # code here
        return 0

    def isEmpty(self):
        """
        :rtype: bool
        """
        # code here
        return False

    def isFull(self):
        """
        :rtype: bool
        """
        # code here
        return False


if __name__ == "__main__":
    main()
