# 559. Maximum Depth of N-ary Tree

**Link:** https://leetcode.com/problems/maximum-depth-of-n-ary-tree/  
**Difficulty:** Easy  
**Topics:** Tree, Depth-First Search, Breadth-First Search

## Question
In an n-ary tree, a node can have any number of children. Given the `root` of one, return its maximum depth: how many nodes are on the longest path from the root down to a leaf.

LeetCode writes these trees level by level, with a `null` after each group of children. The tests here build them out of `Node`s instead.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `root = [1,null,3,2,4,null,5,6]` | `3` | 1 -> 3 -> 5 |
| `root = [1]` | `1` |  |

## Constraints
- The tree has 0 to 10^4 nodes
- The depth is at most 1000
