# 129. Sum Root to Leaf Numbers

**Link:** https://leetcode.com/problems/sum-root-to-leaf-numbers/  
**Difficulty:** Medium  
**Topics:** Tree, Depth-First Search, Binary Tree

## Question
Every node in a binary tree holds a digit from `0` to `9`. Reading from the root down to a leaf (a node with nothing below it) gives a number, so `1 -> 2 -> 3` is `123`.

Given the `root`, return the sum of the numbers from every leaf.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `root = [1,2,3]` | `25` | 12 + 13 |
| `root = [4,9,0,5,1]` | `1026` | 495 + 491 + 40 |

## Constraints
- The tree has 1 to 1000 nodes
- `0 <= Node.val <= 9`
- The tree is at most 10 levels deep
- The answer fits in a 32-bit integer
