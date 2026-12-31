#include <iostream>
#include <string>
#include <vector>

class OrderedStream {
public:
    OrderedStream(int n) {
        // code here
    }

    std::vector<std::string> insert(int idKey, std::string value) {
        // code here
        return {};
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    OrderedStream stream(5);
    for (auto item : stream.insert(3, "ccccc")) std::cout << item << " ";
    std::cout << std::endl;
    for (auto item : stream.insert(1, "aaaaa")) std::cout << item << " ";
    std::cout << std::endl;
    for (auto item : stream.insert(2, "bbbbb")) std::cout << item << " ";
    std::cout << std::endl;
    for (auto item : stream.insert(5, "eeeee")) std::cout << item << " ";
    std::cout << std::endl;
    for (auto item : stream.insert(4, "ddddd")) std::cout << item << " ";
    std::cout << std::endl;
}
#endif
