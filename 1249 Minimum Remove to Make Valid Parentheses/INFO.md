# 1249. Minimum Remove to Make Valid Parentheses

**Link:** https://leetcode.com/problems/minimum-remove-to-make-valid-parentheses/  
**Difficulty:** Medium  
**Topics:** String, Stack

## Question
The string `s` has lowercase letters and parentheses. Remove as few parentheses as possible so that every one left has a match, with the `(` first, and return the result. If there is more than one answer, any of them is accepted.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `s = "lee(t(c)o)de)"` | `"lee(t(c)o)de"` | `"lee(t(co)de)"` and `"lee(t(c)ode)"` work too |
| `s = "a)b(c)d"` | `"ab(c)d"` |  |
| `s = "))(("` | `""` |  |

## Constraints
- `1 <= s.length <= 10^5`
- `s` only contains `(`, `)` and lowercase English letters
