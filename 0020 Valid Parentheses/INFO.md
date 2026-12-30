# 20. Valid Parentheses

**Link:** https://leetcode.com/problems/valid-parentheses/  
**Difficulty:** Easy  
**Topics:** String, Stack

## Question
The string `s` is made of the brackets `(`, `)`, `{`, `}`, `[` and `]`. Return `true` if it is valid, otherwise return `false`. It is valid when:

- Every open bracket is closed by the same type
- Brackets are closed in the right order
- Every closing bracket has an open one before it

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `s = "()"` | `true` |  |
| `s = "()[]{}"` | `true` |  |
| `s = "(]"` | `false` | Closed by the wrong type |
| `s = "([])"` | `true` |  |

## Constraints
- `1 <= s.length <= 10^4`
- `s` only contains brackets
