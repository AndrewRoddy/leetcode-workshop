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

    assert((sorted(run({"a x.txt(1)", "b x.txt(2)"})) == sorted(std::vector<std::vector<std::string>>{}))); // The same name, but different contents
    assert((sorted(run({"a x.txt(1)", "b y.txt(1)", "c z.txt(1)"})) == sorted(std::vector<std::vector<std::string>>{{"a/x.txt", "b/y.txt", "c/z.txt"}}))); // Three matches
    assert((sorted(run({"a x.txt(1) y.txt(2)", "b z.txt(2) w.txt(3)"})) == sorted(std::vector<std::vector<std::string>>{{"a/y.txt", "b/z.txt"}}))); // Only one of them has a match

    { // Biggest
        // 20,000 folders, the most LeetCode allows. Every file has one match
        std::vector<std::string> paths;
        for (int i = 0; i < 20000; ++i) paths.push_back("d" + std::to_string(i) + " f.txt(c" + std::to_string(i % 10000) + ")");
        std::vector<std::vector<std::string>> expected;
        for (int i = 0; i < 10000; ++i) expected.push_back({"d" + std::to_string(i) + "/f.txt", "d" + std::to_string(i + 10000) + "/f.txt"});
        assert((sorted(run(paths)) == sorted(expected)));
    }

    std::cout << "All tests passed!" << std::endl;
}
