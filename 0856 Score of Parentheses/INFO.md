# 856. Score of Parentheses

**Link:** https://leetcode.com/problems/score-of-parentheses/  
**Difficulty:** Medium  
**Topics:** String, Stack

## Question
The string `s` is made of matched parentheses. Return its score:

- `()` is worth 1
- `AB` is worth `A + B`, where `A` and `B` are matched strings
- `(A)` is worth `2 * A`

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `s = "()"` | `1` |  |
| `s = "(())"` | `2` | 2 * 1 |
| `s = "()()"` | `2` | 1 + 1 |

## Constraints
- `2 <= s.length <= 50`
- `s` only contains `(` and `)`, and they all match
