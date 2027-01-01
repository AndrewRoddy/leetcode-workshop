#include <cassert>
#include <iostream>
#include <string>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

// A different five letter word for every id
std::string word(int id) {
    std::string text(5, 'a');
    for (int i = 4; i >= 0; --i, id /= 10) text[i] += id % 10;
    return text;
}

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

    { // 1000 values, the most LeetCode allows. Nothing comes out until the last one
        OrderedStream stream(1000);
        std::vector<std::string> all;
        for (int id = 1; id <= 1000; ++id) all.push_back(word(id));
        for (int id = 1000; id > 1; --id) assert(stream.insert(id, word(id)).empty());
        assert(stream.insert(1, word(1)) == all);
    }

    { // 1000 values in order, so each one comes straight out
        OrderedStream stream(1000);
        for (int id = 1; id <= 1000; ++id) {
            assert(stream.insert(id, word(id)) == std::vector<std::string>{word(id)});
        }
    }

    std::cout << "All tests passed!" << std::endl;
}
