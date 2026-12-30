# 3675. Minimum Operations to Transform String

**Link:** https://leetcode.com/problems/minimum-operations-to-transform-string/  
**Difficulty:** Medium  
**Topics:** String, Greedy

## Question
Given a lowercase string `s`, return the fewest operations needed to turn every character into `'a'`.

In one operation, pick a letter and change every copy of it in the string to the next letter of the alphabet. The alphabet wraps around, so `'z'` becomes `'a'`.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `s = "yz"` | `2` | `"yz"` -> `"zz"` -> `"aa"` |
| `s = "a"` | `0` | Already all `'a'` |

## Constraints
- `1 <= s.length <= 5 * 10^5`
- `s` only contains lowercase English letters
