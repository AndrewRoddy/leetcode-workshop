# 725. Split Linked List in Parts

**Link:** https://leetcode.com/problems/split-linked-list-in-parts/  
**Difficulty:** Medium  
**Topics:** Linked List

## Question
Given the `head` of a linked list and a number `k`, split the list into `k` parts and return them in order.

Make the parts as equal as possible: no two can differ in length by more than 1, and longer parts go first. If there are fewer than `k` nodes, the parts at the end are empty.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `head = [1,2,3], k = 5` | `[[1],[2],[3],[],[]]` | There aren't enough nodes for the last 2 |
| `head = [1,2,3,4,5,6,7,8,9,10], k = 3` | `[[1,2,3,4],[5,6,7],[8,9,10]]` | The first part gets the extra node |

## Constraints
- The list has 0 to 1000 nodes
- `0 <= Node.val <= 1000`
- `1 <= k <= 50`
