#include <cassert>
#include <iostream>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

int main() {
    Solution test;

    assert(test.numTilePossibilities("AAB") == 8);
    assert(test.numTilePossibilities("AAABBC") == 188);
    assert(test.numTilePossibilities("V") == 1);

    assert(test.numTilePossibilities("AA") == 2);
    assert(test.numTilePossibilities("AB") == 4);
    assert(test.numTilePossibilities("AAAAAAA") == 7);
    assert(test.numTilePossibilities("ABCDEFG") == 13699); // All different

    std::cout << "All tests passed!" << std::endl;
}
