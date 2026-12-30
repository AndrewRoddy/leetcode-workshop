# 606. Construct String from Binary Tree

**Link:** https://leetcode.com/problems/construct-string-from-binary-tree/  
**Difficulty:** Medium  
**Topics:** String, Tree, Depth-First Search, Binary Tree

## Question
Turn a binary tree into a string. Given its `root`, write the node's value, then its left side in parentheses, then its right side in parentheses.

Leave out empty parentheses `()`, except when a node has a right side but no left side. There they're needed to show which side it is.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `root = [1,2,3,4]` | `"1(2(4))(3)"` | Without leaving any out it would be `"1(2(4)())(3()())"` |
| `root = [1,2,3,null,4]` | `"1(2()(4))(3)"` | The `()` shows that 4 is on the right |

## Constraints
- The tree has 1 to 10^4 nodes
- `-1000 <= Node.val <= 1000`
