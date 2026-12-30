#include <algorithm>
#include <cassert>
#include <iostream>
#include <string>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

// The answer can be in any order, inside and out, so sort before comparing
template <typename T>
std::vector<std::vector<T>> sorted(std::vector<std::vector<T>> groups) {
    for (auto& group : groups) std::sort(group.begin(), group.end());
    std::sort(groups.begin(), groups.end());
    return groups;
}

// findDuplicate needs variables to reference, so this lets us pass values directly
std::vector<std::vector<std::string>> run(std::vector<std::string> paths) {
    Solution test;
    return test.findDuplicate(paths);
}

int main() {
    assert((sorted(run({"root/a 1.txt(abcd) 2.txt(efgh)", "root/c 3.txt(abcd)", "root/c/d 4.txt(efgh)", "root 4.txt(efgh)"})) == sorted(std::vector<std::vector<std::string>>{{"root/a/2.txt", "root/c/d/4.txt", "root/4.txt"}, {"root/a/1.txt", "root/c/3.txt"}})));
    assert((sorted(run({"root/a 1.txt(abcd) 2.txt(efgh)", "root/c 3.txt(abcd)", "root/c/d 4.txt(efgh)"})) == sorted(std::vector<std::vector<std::string>>{{"root/a/2.txt", "root/c/d/4.txt"}, {"root/a/1.txt", "root/c/3.txt"}})));

    assert((sorted(run({"root 1.txt(a) 2.txt(b)"})) == sorted(std::vector<std::vector<std::string>>{}))); // No matches
    assert((sorted(run({"root 1.txt(same) 2.txt(same)"})) == sorted(std::vector<std::vector<std::string>>{{"root/1.txt", "root/2.txt"}}))); // Both in one folder

    std::cout << "All tests passed!" << std::endl;
}
