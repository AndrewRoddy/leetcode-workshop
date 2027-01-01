#include <cassert>
#include <iostream>
#include <string>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

// longestCommonPrefix needs variables to reference, so this lets us pass values directly
std::string run(std::vector<std::string> strs) {
    Solution test;
    return test.longestCommonPrefix(strs);
}

int main() {
    assert(run({"flower", "flow", "flight"}) == "fl");
    assert(run({"dog", "racecar", "car"}) == "");

    assert(run({"alone"}) == "alone");
    assert(run({"", "b"}) == "");
    assert(run({"ab", "a"}) == "a"); // The whole second string
    assert(run({"same", "same", "same"}) == "same");
    assert(run({"cir", "car"}) == "c");

    assert(run({"xab", "yab"}) == ""); // They share an end, not a start
    assert(run({"abcd", "ab", "abce"}) == "ab");
    assert(run({"abab", "aba", "abc"}) == "ab");
    assert(run({"flower", "flower", "flowed"}) == "flowe");
    assert(run({"a", ""}) == "");

    std::cout << "All tests passed!" << std::endl;
}
