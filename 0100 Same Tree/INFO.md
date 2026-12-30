# 100. Same Tree

**Link:** https://leetcode.com/problems/same-tree/  
**Difficulty:** Easy  
**Topics:** Tree, Depth-First Search, Breadth-First Search, Binary Tree

## Question
Given the roots of two binary trees, `p` and `q`, return `true` if they are the same. That means the same shape, with the same values in the same places.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `p = [1,2,3], q = [1,2,3]` | `true` |  |
| `p = [1,2], q = [1,null,2]` | `false` | 2 is on different sides |
| `p = [1,2,1], q = [1,1,2]` | `false` | The 1 and 2 are swapped |

## Constraints
- Each tree has 0 to 100 nodes
- `-10^4 <= Node.val <= 10^4`
