#include <cassert>
#include <iostream>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

int main() {
    Solution test;

    assert(test.getKth(12, 15, 2) == 13);
    assert(test.getKth(7, 11, 4) == 7);

    assert(test.getKth(1, 1, 1) == 1);
    assert(test.getKth(10, 20, 5) == 13);
    assert(test.getKth(1, 1000, 777) == 570);

    std::cout << "All tests passed!" << std::endl;
}
