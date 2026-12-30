#include <iostream>
#include <vector>

class Solution {
public:
    std::vector<int> findRedundantConnection(std::vector<std::vector<int>>& edges) {
        // code here
        return {};
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    Solution test;
    std::vector<std::vector<int>> edges = {{1, 2}, {1, 3}, {2, 3}};
    for (auto item : test.findRedundantConnection(edges)) std::cout << item << " ";
    std::cout << std::endl;
}
#endif
