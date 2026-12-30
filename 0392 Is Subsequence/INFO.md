# 392. Is Subsequence

**Link:** https://leetcode.com/problems/is-subsequence/  
**Difficulty:** Easy  
**Topics:** Two Pointers, String, Dynamic Programming

## Question
Return `true` if `s` is a subsequence of `t`, otherwise return `false`. That means you can get `s` by removing letters from `t` (or none at all) without changing the order of the rest.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `s = "abc", t = "ahbgdc"` | `true` | **a**h**b**gd**c** |
| `s = "axc", t = "ahbgdc"` | `false` | There's no x |

## Constraints
- `0 <= s.length <= 100`
- `0 <= t.length <= 10^4`
- Both only contain lowercase English letters

**Follow up:** what if there were a billion different `s` to check against the same `t`?
