#include <cassert>
#include <iostream>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

int main() {
    Solution test;

    assert((test.levelOrder(makeTree({3, 9, 20, null, null, 15, 7})) == std::vector<std::vector<int>>{{3}, {9, 20}, {15, 7}}));
    assert((test.levelOrder(makeTree({1})) == std::vector<std::vector<int>>{{1}}));
    assert((test.levelOrder(makeTree({})) == std::vector<std::vector<int>>{}));

    assert((test.levelOrder(makeTree({1, 2, 3, 4, null, null, 5})) == std::vector<std::vector<int>>{{1}, {2, 3}, {4, 5}})); // 4 and 5 have different parents
    assert((test.levelOrder(makeTree({1, null, 2, null, 3})) == std::vector<std::vector<int>>{{1}, {2}, {3}}));

    std::cout << "All tests passed!" << std::endl;
}
