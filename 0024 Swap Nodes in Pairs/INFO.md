# 24. Swap Nodes in Pairs

**Link:** https://leetcode.com/problems/swap-nodes-in-pairs/  
**Difficulty:** Medium  
**Topics:** Linked List, Recursion

## Question
Given the `head` of a linked list, swap every two nodes next to each other and return the new head. If there's an odd node at the end, leave it there.

Move the nodes themselves instead of changing their values.

## Examples
| Input | Output |
| --- | --- |
| `head = [1,2,3,4]` | `[2,1,4,3]` |
| `head = []` | `[]` |
| `head = [1]` | `[1]` |
| `head = [1,2,3]` | `[2,1,3]` |

## Constraints
- The list has 0 to 100 nodes
- `0 <= Node.val <= 100`
