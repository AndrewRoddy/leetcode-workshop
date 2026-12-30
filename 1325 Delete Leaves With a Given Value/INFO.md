# 1325. Delete Leaves With a Given Value

**Link:** https://leetcode.com/problems/delete-leaves-with-a-given-value/  
**Difficulty:** Medium  
**Topics:** Tree, Depth-First Search, Binary Tree

## Question
Given the `root` of a binary tree and a number `target`, delete every leaf with the value `target`. If that turns its parent into a leaf with the value `target`, delete that too, and keep going until there are none left. Return the root.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `root = [1,2,3,2,null,2,4], target = 2` | `[1,null,3,null,4]` | Deleting the bottom 2 makes the 2 above it a leaf |
| `root = [1,3,3,3,2], target = 3` | `[1,3,null,null,2]` |  |
| `root = [1,2,null,2,null,2], target = 2` | `[1]` |  |

## Constraints
- The tree has 1 to 3000 nodes
- `1 <= Node.val, target <= 1000`
