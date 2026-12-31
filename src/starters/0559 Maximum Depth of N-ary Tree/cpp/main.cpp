#include <iostream>
#include <vector>

// LeetCode's n-ary tree node
class Node {
public:
    int val;
    std::vector<Node*> children;
    Node() {}
    Node(int _val) : val(_val) {}
    Node(int _val, std::vector<Node*> _children) : val(_val), children(_children) {}
};

class Solution {
public:
    int maxDepth(Node* root) {
        // code here
        return 0;
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    Solution test;
    Node* three = new Node(3, {new Node(5), new Node(6)});
    std::cout << test.maxDepth(new Node(1, {three, new Node(2), new Node(4)})) << std::endl;
}
#endif
