#include <iostream>
#include <vector>

class Solution {
public:
    int findJudge(int n, std::vector<std::vector<int>>& trust) {
        // code here
        return 0;
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    Solution test;
    std::vector<std::vector<int>> trust = {{1, 2}};
    std::cout << test.findJudge(2, trust) << std::endl;
}
#endif
