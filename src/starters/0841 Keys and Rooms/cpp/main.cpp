#include <iostream>
#include <vector>

class Solution {
public:
    bool canVisitAllRooms(std::vector<std::vector<int>>& rooms) {
        // code here
        return false;
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    Solution test;
    std::vector<std::vector<int>> rooms = {{1}, {2}, {3}, {}};
    std::cout << std::boolalpha << test.canVisitAllRooms(rooms) << std::endl;
}
#endif
