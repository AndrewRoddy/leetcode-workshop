# 366. Find Leaves of Binary Tree

**Link:** https://leetcode.com/problems/find-leaves-of-binary-tree/  
**Difficulty:** Medium (Premium)  
**Topics:** Tree, Depth-First Search, Binary Tree

## Question
Given the `root` of a binary tree, collect all of the leaves (nodes with nothing below them), remove them, and repeat until the tree is empty. Return the values collected each time. The order inside each group doesn't matter.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `root = [1,2,3,4,5]` | `[[4,5,3],[2],[1]]` | Removing 4, 5 and 3 makes 2 a leaf |
| `root = [1]` | `[[1]]` |  |

## Constraints
- The tree has 1 to 100 nodes
- `-100 <= Node.val <= 100`
