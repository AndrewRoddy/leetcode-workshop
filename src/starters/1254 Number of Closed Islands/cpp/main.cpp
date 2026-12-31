#include <iostream>
#include <vector>

class Solution {
public:
    int closedIsland(std::vector<std::vector<int>>& grid) {
        // code here
        return 0;
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    Solution test;
    std::vector<std::vector<int>> grid = {{0, 0, 1, 0, 0}, {0, 1, 0, 1, 0}, {0, 1, 1, 1, 0}};
    std::cout << test.closedIsland(grid) << std::endl;
}
#endif
