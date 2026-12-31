#include <iostream>
#include <vector>

class Solution {
public:
    std::vector<int> eventualSafeNodes(std::vector<std::vector<int>>& graph) {
        // code here
        return {};
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    Solution test;
    std::vector<std::vector<int>> graph = {{1, 2}, {2, 3}, {5}, {0}, {5}, {}, {}};
    for (auto item : test.eventualSafeNodes(graph)) std::cout << item << " ";
    std::cout << std::endl;
}
#endif
