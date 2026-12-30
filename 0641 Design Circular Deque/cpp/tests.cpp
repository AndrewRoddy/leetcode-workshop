#include <cassert>
#include <iostream>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

int main() {
    { // Examples
        MyCircularDeque deque(3);
        assert(deque.insertLast(1) == true);
        assert(deque.insertLast(2) == true);
        assert(deque.insertFront(3) == true);
        assert(deque.insertFront(4) == false);
        assert(deque.getRear() == 2);
        assert(deque.isFull() == true);
        assert(deque.deleteLast() == true);
        assert(deque.insertFront(4) == true);
        assert(deque.getFront() == 4);
    }

    { // Empty
        MyCircularDeque deque(2);
        assert(deque.isEmpty() == true);
        assert(deque.isFull() == false);
        assert(deque.getFront() == -1);
        assert(deque.getRear() == -1);
        assert(deque.deleteFront() == false);
        assert(deque.deleteLast() == false);
    }

    { // Wraps around
        MyCircularDeque deque(2);
        assert(deque.insertLast(1) == true);
        assert(deque.insertLast(2) == true);
        assert(deque.deleteFront() == true);
        assert(deque.insertLast(3) == true);
        assert(deque.getFront() == 2);
        assert(deque.getRear() == 3);
        assert(deque.insertLast(4) == false);
        assert(deque.deleteFront() == true);
        assert(deque.deleteFront() == true);
        assert(deque.isEmpty() == true);
    }

    std::cout << "All tests passed!" << std::endl;
}
