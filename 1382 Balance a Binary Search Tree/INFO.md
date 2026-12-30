# 1382. Balance a Binary Search Tree

**Link:** https://leetcode.com/problems/balance-a-binary-search-tree/  
**Difficulty:** Medium  
**Topics:** Divide and Conquer, Greedy, Tree, Depth-First Search, Binary Search Tree, Binary Tree

## Question
Given the `root` of a binary search tree, return a balanced binary search tree with the same values. Balanced means that at every node, the heights of the two sides differ by at most 1. Any valid answer is accepted.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `root = [1,null,2,null,3,null,4,null,null]` | `[2,1,3,null,null,null,4]` | `[3,1,4,null,2]` works too |
| `root = [2,1,3]` | `[2,1,3]` | Already balanced |

## Constraints
- The tree has 1 to 10^4 nodes
- `1 <= Node.val <= 10^5`
