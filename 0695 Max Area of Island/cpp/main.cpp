#include <iostream>
#include <vector>

class Solution {
public:
    int maxAreaOfIsland(std::vector<std::vector<int>>& grid) {
        // code here
        return 0;
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    Solution test;
    std::vector<std::vector<int>> grid = {{1, 1, 0}, {0, 1, 0}, {0, 0, 1}};
    std::cout << test.maxAreaOfIsland(grid) << std::endl;
}
#endif
