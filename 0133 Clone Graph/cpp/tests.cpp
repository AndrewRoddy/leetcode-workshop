#include <cassert>
#include <iostream>
#include <map>
#include <set>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

// Builds a graph from LeetCode's format, and returns every node in order
std::vector<Node*> makeGraph(std::vector<std::vector<int>> neighbors) {
    std::vector<Node*> nodes;
    for (size_t i = 0; i < neighbors.size(); ++i) nodes.push_back(new Node(i + 1));
    for (size_t i = 0; i < neighbors.size(); ++i) {
        for (int neighbor : neighbors[i]) nodes[i]->neighbors.push_back(nodes[neighbor - 1]);
    }
    return nodes;
}

// The copy has to be connected the same way, without using any of the original nodes
bool isValid(std::vector<std::vector<int>> neighbors) {
    Solution test;
    std::vector<Node*> nodes = makeGraph(neighbors);
    std::set<Node*> originals(nodes.begin(), nodes.end());
    Node* copy = test.cloneGraph(nodes.empty() ? nullptr : nodes[0]);
    if (nodes.empty() || !copy) return nodes.empty() && !copy;

    std::map<int, Node*> found = {{copy->val, copy}};
    std::vector<Node*> next = {copy};
    while (!next.empty()) {
        Node* node = next.back();
        next.pop_back();
        if (originals.count(node) || node->val < 1 || node->val > (int)neighbors.size()) return false;

        std::vector<int> values;
        for (Node* neighbor : node->neighbors) {
            if (!neighbor) return false;
            values.push_back(neighbor->val);
            if (!found.count(neighbor->val)) {
                found[neighbor->val] = neighbor;
                next.push_back(neighbor);
            }
            if (found[neighbor->val] != neighbor) return false; // Copied the same node twice
        }
        if (values != neighbors[node->val - 1]) return false;
    }
    return copy->val == 1 && found.size() == nodes.size();
}

int main() {
    assert(isValid({{2, 4}, {1, 3}, {2, 4}, {1, 3}}));
    assert(isValid({std::vector<int>{}})); // One node with no neighbors
    assert(isValid({})); // No nodes

    assert(isValid({{2}, {1}}));
    assert(isValid({{2, 3}, {1, 3}, {1, 2}}));
    assert(isValid({{2}, {1, 3}, {2, 4}, {3}})); // A line

    assert(isValid({{2, 3, 4}, {1}, {1}, {1}})); // All connected to the first one

    { // Biggest
        // 100 nodes in one big circle, the most LeetCode allows
        std::vector<std::vector<int>> node;
        for (int i = 0; i < 100; ++i) node.push_back({(i + 99) % 100 + 1, (i + 1) % 100 + 1});
        assert(isValid(node));
    }

    std::cout << "All tests passed!" << std::endl;
}
