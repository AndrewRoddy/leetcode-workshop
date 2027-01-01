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

    { // Room for one
        MyCircularDeque deque(1);
        assert(deque.insertFront(0) == true);
        assert(deque.getFront() == 0);
        assert(deque.getRear() == 0); // The same one
        assert(deque.isFull() == true);
        assert(deque.insertLast(4) == false);
        assert(deque.deleteLast() == true);
        assert(deque.insertLast(7) == true);
        assert(deque.getFront() == 7);
    }

    { // Front wraps around
        MyCircularDeque deque(3);
        assert(deque.insertFront(1) == true);
        assert(deque.insertFront(2) == true);
        assert(deque.insertLast(3) == true);
        assert(deque.getFront() == 2);
        assert(deque.getRear() == 3);
        assert(deque.deleteFront() == true);
        assert(deque.getFront() == 1);
        assert(deque.deleteLast() == true);
        assert(deque.getRear() == 1);
        assert(deque.insertFront(4) == true);
        assert(deque.insertFront(5) == true);
        assert(deque.isFull() == true);
        assert(deque.getFront() == 5);
        assert(deque.getRear() == 1);
    }

    { // Biggest
        // Room for 1000, the most LeetCode allows. Then the first 300 move to the back
        MyCircularDeque deque(1000);
        for (int i = 0; i < 1000; ++i) assert(deque.insertLast(i) == true);
        assert(deque.isFull() == true);
        for (int i = 0; i < 300; ++i) {
            assert(deque.getFront() == i);
            assert(deque.deleteFront() == true);
            assert(deque.insertLast(i) == true);
        }
        assert(deque.getFront() == 300);
        assert(deque.getRear() == 299);
    }

    std::cout << "All tests passed!" << std::endl;
}
