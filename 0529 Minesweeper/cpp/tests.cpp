#include <cassert>
#include <iostream>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

// updateBoard needs variables to reference, so this lets us pass values directly
std::vector<std::vector<char>> run(std::vector<std::vector<char>> board, std::vector<int> click) {
    Solution test;
    return test.updateBoard(board, click);
}

int main() {
    assert((run({{'E', 'E', 'E', 'E', 'E'}, {'E', 'E', 'M', 'E', 'E'}, {'E', 'E', 'E', 'E', 'E'}, {'E', 'E', 'E', 'E', 'E'}}, {3, 0}) == std::vector<std::vector<char>>{{'B', '1', 'E', '1', 'B'}, {'B', '1', 'M', '1', 'B'}, {'B', '1', '1', '1', 'B'}, {'B', 'B', 'B', 'B', 'B'}}));
    assert((run({{'B', '1', 'E', '1', 'B'}, {'B', '1', 'M', '1', 'B'}, {'B', '1', '1', '1', 'B'}, {'B', 'B', 'B', 'B', 'B'}}, {1, 2}) == std::vector<std::vector<char>>{{'B', '1', 'E', '1', 'B'}, {'B', '1', 'X', '1', 'B'}, {'B', '1', '1', '1', 'B'}, {'B', 'B', 'B', 'B', 'B'}}));

    assert((run({{'E'}}, {0, 0}) == std::vector<std::vector<char>>{{'B'}}));
    assert((run({{'M'}}, {0, 0}) == std::vector<std::vector<char>>{{'X'}}));
    assert((run({{'M', 'E'}, {'E', 'M'}}, {0, 1}) == std::vector<std::vector<char>>{{'M', '2'}, {'E', 'M'}})); // Next to a mine, so nothing else is revealed
    assert((run({{'M', 'M', 'M'}, {'M', 'E', 'M'}, {'M', 'M', 'M'}}, {1, 1}) == std::vector<std::vector<char>>{{'M', 'M', 'M'}, {'M', '8', 'M'}, {'M', 'M', 'M'}}));

    std::cout << "All tests passed!" << std::endl;
}
