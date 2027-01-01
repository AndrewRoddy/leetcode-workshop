#include <cassert>
#include <iostream>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

int main() {
    Solution test;

    assert(test.sumRootToLeaf(makeTree({1, 0, 1, 0, 1, 0, 1})) == 22);
    assert(test.sumRootToLeaf(makeTree({0})) == 0);

    assert(test.sumRootToLeaf(makeTree({1})) == 1);
    assert(test.sumRootToLeaf(makeTree({1, 1})) == 3); // Only one leaf
    assert(test.sumRootToLeaf(makeTree({1, null, 0})) == 2);
    assert(test.sumRootToLeaf(makeTree({0, 1, 0, null, 1})) == 3); // Starts with a 0

    // 31 ones in a row is the biggest number that fits in 32 bits
    std::vector<std::optional<int>> ones = {1};
    for (int i = 0; i < 30; ++i) {
        ones.push_back(null);
        ones.push_back(1);
    }
    assert(test.sumRootToLeaf(makeTree(ones)) == 2147483647);

    // A full tree of 511 nodes, with 0 on the left and 1 on the right. The leaves are 256 to 511 in binary
    std::vector<std::optional<int>> full;
    for (int i = 1; i <= 511; ++i) full.push_back(i % 2);
    assert(test.sumRootToLeaf(makeTree(full)) == 98176);

    std::cout << "All tests passed!" << std::endl;
}
