#include <iostream>
#include <string>
#include <vector>

class Solution {
public:
    std::vector<int> partitionLabels(std::string s) {
        // code here
        return {};
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    Solution test;
    for (auto item : test.partitionLabels("ababcbacadefegdehijhklij")) std::cout << item << " ";
    std::cout << std::endl;
}
#endif
