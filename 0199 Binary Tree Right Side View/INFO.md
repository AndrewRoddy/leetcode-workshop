# 199. Binary Tree Right Side View

**Link:** https://leetcode.com/problems/binary-tree-right-side-view/  
**Difficulty:** Medium  
**Topics:** Tree, Depth-First Search, Breadth-First Search, Binary Tree

## Question
Imagine standing to the right of a binary tree. Given its `root`, return the values you can see, from top to bottom. That is the last value on each level.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `root = [1,2,3,null,5,null,4]` | `[1,3,4]` |  |
| `root = [1,2,3,4,null,null,null,5]` | `[1,3,4,5]` | The left side shows where the right side isn't as deep |
| `root = [1,null,3]` | `[1,3]` |  |
| `root = []` | `[]` |  |

## Constraints
- The tree has 0 to 100 nodes
- `-100 <= Node.val <= 100`
