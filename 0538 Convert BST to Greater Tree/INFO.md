# 538. Convert BST to Greater Tree

**Link:** https://leetcode.com/problems/convert-bst-to-greater-tree/  
**Difficulty:** Medium  
**Topics:** Tree, Depth-First Search, Binary Search Tree, Binary Tree

## Question
Given the `root` of a binary search tree, change every value to itself plus the sum of all the larger values in the tree. Return the root.

This is the same question as 1038 Binary Search Tree to Greater Sum Tree, except the tree can be empty and values can be negative.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `root = [4,1,6,0,2,5,7,null,null,null,3,null,null,null,8]` | `[30,36,21,36,35,26,15,null,null,null,33,null,null,null,8]` | The 6 becomes 6 + 7 + 8 = 21 |
| `root = [0,null,1]` | `[1,null,1]` |  |

## Constraints
- The tree has 0 to 10^4 nodes
- `-10^4 <= Node.val <= 10^4`
- Every value is different
