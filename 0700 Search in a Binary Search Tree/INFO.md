# 700. Search in a Binary Search Tree

**Link:** https://leetcode.com/problems/search-in-a-binary-search-tree/  
**Difficulty:** Easy  
**Topics:** Tree, Binary Search Tree, Binary Tree

## Question
In a binary search tree, everything to the left of a node is smaller than it, and everything to the right is larger.

Given the `root` of a binary search tree and a number `val`, find the node with that value and return it, along with everything below it. If it isn't in the tree, return `null`.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `root = [4,2,7,1,3], val = 2` | `[2,1,3]` | The node 2, with 1 and 3 below it |
| `root = [4,2,7,1,3], val = 5` | `[]` | 5 isn't in the tree |

## Constraints
- The tree has 1 to 5000 nodes
- `1 <= Node.val <= 10^7`
- `root` is a binary search tree
- `1 <= val <= 10^7`
