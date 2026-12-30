# 1047. Remove All Adjacent Duplicates In String

**Link:** https://leetcode.com/problems/remove-all-adjacent-duplicates-in-string/  
**Difficulty:** Easy  
**Topics:** String, Stack

## Question
Given a lowercase string `s`, remove two equal letters that are next to each other, and keep going until there are none left. Return what remains. The order you remove them in doesn't change the answer.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `s = "abbaca"` | `"ca"` | `"abbaca"` -> `"aaca"` -> `"ca"` |
| `s = "azxxzy"` | `"ay"` | `"azxxzy"` -> `"azzy"` -> `"ay"` |

## Constraints
- `1 <= s.length <= 10^5`
- `s` only contains lowercase English letters
