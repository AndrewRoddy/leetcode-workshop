#include <iostream>
#include <vector>

class Solution {
public:
    int countComponents(int n, std::vector<std::vector<int>>& edges) {
        // code here
        return 0;
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    Solution test;
    std::vector<std::vector<int>> edges = {{0, 1}, {1, 2}, {3, 4}};
    std::cout << test.countComponents(5, edges) << std::endl;
}
#endif
