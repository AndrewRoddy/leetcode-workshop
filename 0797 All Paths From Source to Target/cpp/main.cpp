#include <iostream>
#include <vector>

class Solution {
public:
    std::vector<std::vector<int>> allPathsSourceTarget(std::vector<std::vector<int>>& graph) {
        // code here
        return {};
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    Solution test;
    std::vector<std::vector<int>> graph = {{1, 2}, {3}, {3}, {}};
    for (auto row : test.allPathsSourceTarget(graph)) {
        for (auto item : row) std::cout << item << " ";
        std::cout << std::endl;
    }
}
#endif
