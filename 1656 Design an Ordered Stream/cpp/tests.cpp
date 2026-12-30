#include <cassert>
#include <iostream>
#include <string>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

int main() {
    { // Examples
        OrderedStream stream(5);
        assert((stream.insert(3, "ccccc") == std::vector<std::string>{}));
        assert((stream.insert(1, "aaaaa") == std::vector<std::string>{"aaaaa"}));
        assert((stream.insert(2, "bbbbb") == std::vector<std::string>{"bbbbb", "ccccc"}));
        assert((stream.insert(5, "eeeee") == std::vector<std::string>{}));
        assert((stream.insert(4, "ddddd") == std::vector<std::string>{"ddddd", "eeeee"}));
    }

    { // One value
        OrderedStream stream(1);
        assert((stream.insert(1, "hello") == std::vector<std::string>{"hello"}));
    }

    { // Backwards
        OrderedStream stream(3);
        assert((stream.insert(3, "ccccc") == std::vector<std::string>{}));
        assert((stream.insert(2, "bbbbb") == std::vector<std::string>{}));
        assert((stream.insert(1, "aaaaa") == std::vector<std::string>{"aaaaa", "bbbbb", "ccccc"}));
    }

    std::cout << "All tests passed!" << std::endl;
}
