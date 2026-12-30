# 863. All Nodes Distance K in Binary Tree

**Link:** https://leetcode.com/problems/all-nodes-distance-k-in-binary-tree/  
**Difficulty:** Medium  
**Topics:** Hash Table, Tree, Depth-First Search, Breadth-First Search, Binary Tree

## Question
Given the `root` of a binary tree, one of its nodes `target`, and a number `k`, return the values of every node exactly `k` steps from `target`, in any order. A step goes from a node to its parent or to either child.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `root = [3,5,1,6,2,0,8,null,null,7,4], target = 5, k = 2` | `[7,4,1]` | 7 and 4 are below 5, and 1 is on the other side of 3 |
| `root = [1], target = 1, k = 3` | `[]` |  |

## Constraints
- The tree has 1 to 500 nodes
- `0 <= Node.val <= 500`
- Every value is different
- `target` is a node in the tree
- `0 <= k <= 1000`
