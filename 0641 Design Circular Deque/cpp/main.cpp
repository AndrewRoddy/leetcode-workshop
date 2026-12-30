#include <iostream>

class MyCircularDeque {
public:
    MyCircularDeque(int k) {
        // code here
    }

    bool insertFront(int value) {
        // code here
        return false;
    }

    bool insertLast(int value) {
        // code here
        return false;
    }

    bool deleteFront() {
        // code here
        return false;
    }

    bool deleteLast() {
        // code here
        return false;
    }

    int getFront() {
        // code here
        return 0;
    }

    int getRear() {
        // code here
        return 0;
    }

    bool isEmpty() {
        // code here
        return false;
    }

    bool isFull() {
        // code here
        return false;
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    MyCircularDeque deque(3);
    std::cout << std::boolalpha << deque.insertLast(1) << std::endl;
    std::cout << std::boolalpha << deque.insertLast(2) << std::endl;
    std::cout << std::boolalpha << deque.insertFront(3) << std::endl;
    std::cout << std::boolalpha << deque.insertFront(4) << std::endl;
    std::cout << deque.getRear() << std::endl;
    std::cout << std::boolalpha << deque.isFull() << std::endl;
    std::cout << std::boolalpha << deque.deleteLast() << std::endl;
    std::cout << std::boolalpha << deque.insertFront(4) << std::endl;
    std::cout << deque.getFront() << std::endl;
}
#endif
