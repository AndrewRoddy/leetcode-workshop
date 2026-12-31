#include <iostream>
#include <vector>

// LeetCode's graph node
class Node {
public:
    int val;
    std::vector<Node*> neighbors;
    Node() : val(0) {}
    Node(int _val) : val(_val) {}
    Node(int _val, std::vector<Node*> _neighbors) : val(_val), neighbors(_neighbors) {}
};

class Solution {
public:
    Node* cloneGraph(Node* node) {
        // code here
        return nullptr;
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    Solution test;
    Node* one = new Node(1);
    Node* two = new Node(2, {one});
    one->neighbors = {two};

    Node* copy = test.cloneGraph(one);
    if (copy) std::cout << copy->val << " is next to " << copy->neighbors[0]->val << std::endl;
    else std::cout << "null" << std::endl;
}
#endif
