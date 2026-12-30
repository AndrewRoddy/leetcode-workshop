# 814. Binary Tree Pruning

**Link:** https://leetcode.com/problems/binary-tree-pruning/  
**Difficulty:** Medium  
**Topics:** Tree, Depth-First Search, Binary Tree

## Question
Every node in a binary tree holds a `0` or a `1`. Given its `root`, remove every subtree that doesn't contain a `1`, and return the root. A node's subtree is the node and everything below it.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `root = [1,null,0,0,1]` | `[1,null,0,null,1]` | The 0 with a 1 below it stays |
| `root = [1,0,1,0,0,0,1]` | `[1,null,1,null,1]` |  |
| `root = [1,1,0,1,1,0,1,0]` | `[1,1,0,1,1,null,1]` |  |

## Constraints
- The tree has 1 to 200 nodes
- `Node.val` is `0` or `1`
