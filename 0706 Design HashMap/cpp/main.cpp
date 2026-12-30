#include <iostream>

class MyHashMap {
public:
    MyHashMap() {
        // code here
    }

    void put(int key, int value) {
        // code here
    }

    int get(int key) {
        // code here
        return 0;
    }

    void remove(int key) {
        // code here
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    MyHashMap map;
    map.put(1, 1);
    map.put(2, 2);
    std::cout << map.get(1) << std::endl;
    std::cout << map.get(3) << std::endl;
    map.put(2, 1);
    std::cout << map.get(2) << std::endl;
    map.remove(2);
    std::cout << map.get(2) << std::endl;
}
#endif
