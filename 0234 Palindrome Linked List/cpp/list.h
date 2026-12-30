#pragma once
#include <iostream>
#include <vector>

// LeetCode's linked list node
struct ListNode {
    int val;
    ListNode *next;
    ListNode() : val(0), next(nullptr) {}
    ListNode(int x) : val(x), next(nullptr) {}
    ListNode(int x, ListNode *next) : val(x), next(next) {}
};

inline ListNode* makeList(std::vector<int> values) {
    ListNode start;
    ListNode* end = &start;
    for (int value : values) end = end->next = new ListNode(value);
    return start.next;
}

inline std::vector<int> listValues(ListNode* head) {
    std::vector<int> values;
    for (; head; head = head->next) values.push_back(head->val);
    return values;
}

inline void printList(ListNode* head) {
    for (int value : listValues(head)) std::cout << value << " ";
    std::cout << std::endl;
}
