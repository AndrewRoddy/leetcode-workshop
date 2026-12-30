# 872. Leaf-Similar Trees

**Link:** https://leetcode.com/problems/leaf-similar-trees/  
**Difficulty:** Easy  
**Topics:** Tree, Depth-First Search, Binary Tree

## Question
A tree's leaves (the nodes with nothing below them), read from left to right, make a sequence. Return `true` if the trees `root1` and `root2` have the same leaf sequence, otherwise return `false`.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `root1 = [3,5,1,6,2,9,8,null,null,7,4], root2 = [3,5,1,6,7,4,2,null,null,null,null,null,null,9,8]` | `true` | Both are 6, 7, 4, 9, 8 |
| `root1 = [1,2,3], root2 = [1,3,2]` | `false` | 2, 3 is not the same as 3, 2 |

## Constraints
- Each tree has 1 to 200 nodes
- `0 <= Node.val <= 200`
