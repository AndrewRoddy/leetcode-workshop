#include <cassert>
#include <iostream>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

int main() {
    { // Examples
        MyHashMap map;
        map.put(1, 1);
        map.put(2, 2);
        assert(map.get(1) == 1);
        assert(map.get(3) == -1);
        map.put(2, 1);
        assert(map.get(2) == 1);
        map.remove(2);
        assert(map.get(2) == -1);
    }

    { // Edges
        MyHashMap map;
        map.remove(5); // Removing a missing key does nothing
        map.put(0, 0);
        assert(map.get(0) == 0);
        map.put(1000000, 7);
        assert(map.get(1000000) == 7);
        assert(map.get(0) == 0);
    }

    { // Possible collisions
        MyHashMap map;
        map.put(1, 10);
        map.put(1001, 20);
        map.put(10001, 30);
        map.remove(1001);
        assert(map.get(1) == 10);
        assert(map.get(1001) == -1);
        assert(map.get(10001) == 30);
    }

    std::cout << "All tests passed!" << std::endl;
}
