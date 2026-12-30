# 94. Binary Tree Inorder Traversal

**Link:** https://leetcode.com/problems/binary-tree-inorder-traversal/  
**Difficulty:** Easy  
**Topics:** Stack, Tree, Depth-First Search, Binary Tree

## Question
Given the `root` of a binary tree, return its values in inorder: everything on the left, then the node, then everything on the right.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `root = [1,null,2,3]` | `[1,3,2]` | 1 has nothing on its left, and 3 is to the left of 2 |
| `root = []` | `[]` |  |
| `root = [1]` | `[1]` |  |

## Constraints
- The tree has 0 to 100 nodes
- `-100 <= Node.val <= 100`

**Follow up:** can it be done with a loop instead of recursion?
