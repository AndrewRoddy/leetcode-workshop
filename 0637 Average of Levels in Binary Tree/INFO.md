# 637. Average of Levels in Binary Tree

**Link:** https://leetcode.com/problems/average-of-levels-in-binary-tree/  
**Difficulty:** Easy  
**Topics:** Tree, Depth-First Search, Breadth-First Search, Binary Tree

## Question
Given the `root` of a binary tree, return the average value of each level, from top to bottom. Answers within `10^-5` of the right one are accepted.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `root = [3,9,20,null,null,15,7]` | `[3.0,14.5,11.0]` | 3, then (9 + 20) / 2, then (15 + 7) / 2 |
| `root = [3,9,20,15,7]` | `[3.0,14.5,11.0]` | 15 and 7 are under 9 this time |

## Constraints
- The tree has 1 to 10^4 nodes
- `-2^31 <= Node.val <= 2^31 - 1`
