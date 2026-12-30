#include <iostream>
#include <string>
#include <vector>

class Solution {
public:
    std::vector<std::vector<std::string>> findDuplicate(std::vector<std::string>& paths) {
        // code here
        return {};
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    Solution test;
    std::vector<std::string> paths = {"root/a 1.txt(abcd) 2.txt(efgh)", "root/c 3.txt(abcd)", "root/c/d 4.txt(efgh)", "root 4.txt(efgh)"};
    for (auto row : test.findDuplicate(paths)) {
        for (auto item : row) std::cout << item << " ";
        std::cout << std::endl;
    }
}
#endif
