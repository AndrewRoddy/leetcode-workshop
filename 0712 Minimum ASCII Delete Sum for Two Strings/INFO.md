# 712. Minimum ASCII Delete Sum for Two Strings

**Link:** https://leetcode.com/problems/minimum-ascii-delete-sum-for-two-strings/  
**Difficulty:** Medium  
**Topics:** String, Dynamic Programming

## Question
Delete letters from `s1` and `s2` until they are the same. Each deletion costs the ASCII value of the letter (`a` is 97, `b` is 98, up to `z` at 122). Return the lowest total cost.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `s1 = "sea", s2 = "eat"` | `231` | Delete `s` (115) and `t` (116), leaving `"ea"` |
| `s1 = "delete", s2 = "leet"` | `403` | Delete `d`, `e` and one more `e`, leaving `"let"` |

## Constraints
- `1 <= s1.length, s2.length <= 1000`
- Both only contain lowercase English letters
