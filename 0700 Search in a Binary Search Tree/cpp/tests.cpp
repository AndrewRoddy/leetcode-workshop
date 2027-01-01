#include <cassert>
#include <iostream>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

int main() {
    Solution test;

    assert(sameTree(test.searchBST(makeTree({4, 2, 7, 1, 3}), 2), makeTree({2, 1, 3})));
    assert(sameTree(test.searchBST(makeTree({4, 2, 7, 1, 3}), 5), makeTree({})));

    assert(sameTree(test.searchBST(makeTree({1}), 1), makeTree({1})));
    assert(sameTree(test.searchBST(makeTree({1}), 2), makeTree({})));
    assert(sameTree(test.searchBST(makeTree({4, 2, 7, 1, 3}), 4), makeTree({4, 2, 7, 1, 3}))); // The root itself
    assert(sameTree(test.searchBST(makeTree({10, 5, 15, null, 8, 12}), 12), makeTree({12})));

    // 5000 nodes in one long chain to the right, the most LeetCode allows
    std::vector<std::optional<int>> chain = {1};
    for (int i = 2; i <= 5000; ++i) {
        chain.push_back(null);
        chain.push_back(i);
    }
    assert(sameTree(test.searchBST(makeTree(chain), 5000), makeTree({5000})));
    assert(sameTree(test.searchBST(makeTree(chain), 5001), makeTree({})));

    std::cout << "All tests passed!" << std::endl;
}
