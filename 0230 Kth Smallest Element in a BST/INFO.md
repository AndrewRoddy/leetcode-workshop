# 230. Kth Smallest Element in a BST

**Link:** https://leetcode.com/problems/kth-smallest-element-in-a-bst/  
**Difficulty:** Medium  
**Topics:** Tree, Depth-First Search, Binary Search Tree, Binary Tree

## Question
Given the `root` of a binary search tree and a number `k`, return the `k`th smallest value in it, counting from 1.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `root = [3,1,4,null,2], k = 1` | `1` |  |
| `root = [5,3,6,2,4,null,null,1], k = 3` | `3` | In order: 1, 2, 3, 4, 5, 6 |

## Constraints
- The tree has `n` nodes
- `1 <= k <= n <= 10^4`
- `0 <= Node.val <= 10^4`

**Follow up:** what if the tree changed often, and you needed the `k`th smallest often?
