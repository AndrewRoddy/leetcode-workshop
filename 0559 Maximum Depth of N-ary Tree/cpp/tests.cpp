#include <cassert>
#include <iostream>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

int main() {
    Solution test;

    Node* three = new Node(3, {new Node(5), new Node(6)});
    assert(test.maxDepth(new Node(1, {three, new Node(2), new Node(4)})) == 3);
    assert(test.maxDepth(new Node(1)) == 1);

    assert(test.maxDepth(nullptr) == 0);
    assert(test.maxDepth(new Node(1, {new Node(2), new Node(3), new Node(4)})) == 2);

    // One long chain
    Node* chain = new Node(1);
    for (int i = 2; i <= 1000; ++i) chain = new Node(i, {chain});
    assert(test.maxDepth(chain) == 1000);

    std::cout << "All tests passed!" << std::endl;
}
