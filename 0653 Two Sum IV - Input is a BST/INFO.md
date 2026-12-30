# 653. Two Sum IV - Input is a BST

**Link:** https://leetcode.com/problems/two-sum-iv-input-is-a-bst/  
**Difficulty:** Easy  
**Topics:** Hash Table, Two Pointers, Tree, Depth-First Search, Breadth-First Search, Binary Search Tree, Binary Tree

## Question
Given the `root` of a binary search tree and a number `k`, return `true` if two different nodes add up to `k`, otherwise return `false`.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `root = [5,3,6,2,4,null,7], k = 9` | `true` | 5 + 4 = 9 |
| `root = [5,3,6,2,4,null,7], k = 28` | `false` |  |

## Constraints
- The tree has 1 to 10^4 nodes
- `-10^4 <= Node.val <= 10^4`
- `root` is a binary search tree
- `-10^5 <= k <= 10^5`
