# 1022. Sum of Root To Leaf Binary Numbers

**Link:** https://leetcode.com/problems/sum-of-root-to-leaf-binary-numbers/  
**Difficulty:** Easy  
**Topics:** Tree, Depth-First Search, Binary Tree

## Question
Every node in a binary tree holds a `0` or a `1`. Reading the values from the root down to a leaf gives a binary number, with the root as its first digit.

Return the sum of the numbers from every leaf. A leaf is a node with nothing below it.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `root = [1,0,1,0,1,0,1]` | `22` | 100 + 101 + 110 + 111 in binary is 4 + 5 + 6 + 7 |
| `root = [0]` | `0` |  |

## Constraints
- The tree has 1 to 1000 nodes
- `Node.val` is `0` or `1`
- The answer fits in a 32-bit integer
