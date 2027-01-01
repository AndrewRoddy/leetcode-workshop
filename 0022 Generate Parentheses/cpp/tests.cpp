#include <algorithm>
#include <cassert>
#include <iostream>
#include <string>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

// The answer can be in any order, so sort before comparing
template <typename T>
std::vector<T> sorted(std::vector<T> items) {
    std::sort(items.begin(), items.end());
    return items;
}

int main() {
    Solution test;

    assert((sorted(test.generateParenthesis(3)) == sorted(std::vector<std::string>{"((()))", "(()())", "(())()", "()(())", "()()()"})));
    assert((sorted(test.generateParenthesis(1)) == sorted(std::vector<std::string>{"()"})));

    assert((sorted(test.generateParenthesis(2)) == sorted(std::vector<std::string>{"(())", "()()"})));

    assert((sorted(test.generateParenthesis(4)) == sorted(std::vector<std::string>{"(((())))", "((()()))", "((())())", "((()))()", "(()(()))", "(()()())", "(()())()", "(())(())", "(())()()", "()((()))", "()(()())", "()(())()", "()()(())", "()()()()"})));

    assert((sorted(test.generateParenthesis(5)) == sorted(std::vector<std::string>{"((((()))))", "(((()())))", "(((())()))", "(((()))())", "(((())))()", "((()(())))", "((()()()))", "((()())())", "((()()))()", "((())(()))", "((())()())", "((())())()", "((()))(())", "((()))()()", "(()((())))", "(()(()()))", "(()(())())", "(()(()))()", "(()()(()))", "(()()()())", "(()()())()", "(()())(())", "(()())()()", "(())((()))", "(())(()())", "(())(())()", "(())()(())", "(())()()()", "()(((())))", "()((()()))", "()((())())", "()((()))()", "()(()(()))", "()(()()())", "()(()())()", "()(())(())", "()(())()()", "()()((()))", "()()(()())", "()()(())()", "()()()(())", "()()()()()"})));

    std::cout << "All tests passed!" << std::endl;
}
