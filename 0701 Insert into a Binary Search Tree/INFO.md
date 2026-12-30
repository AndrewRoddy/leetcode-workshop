# 701. Insert into a Binary Search Tree

**Link:** https://leetcode.com/problems/insert-into-a-binary-search-tree/  
**Difficulty:** Medium  
**Topics:** Tree, Binary Search Tree, Binary Tree

## Question
Given the `root` of a binary search tree and a number `val` that isn't in it, add `val` and return the root. The result has to be a binary search tree. If there is more than one way, any of them is accepted.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `root = [4,2,7,1,3], val = 5` | `[4,2,7,1,3,5]` | 5 can go on the left of 7. It could also become the root |
| `root = [40,20,60,10,30,50,70], val = 25` | `[40,20,60,10,30,50,70,null,null,25]` |  |
| `root = [], val = 5` | `[5]` |  |

## Constraints
- The tree has 0 to 10^4 nodes
- `-10^8 <= Node.val, val <= 10^8`
- Every value is different
