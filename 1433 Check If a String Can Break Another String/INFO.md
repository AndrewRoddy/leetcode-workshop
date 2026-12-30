# 1433. Check If a String Can Break Another String

**Link:** https://leetcode.com/problems/check-if-a-string-can-break-another-string/  
**Difficulty:** Medium  
**Topics:** String, Greedy, Sorting

## Question
`s1` and `s2` are the same length. One string breaks another if, at every position, its letter is the same or later in the alphabet.

You can rearrange the letters of both strings. Return `true` if some arrangement lets either one break the other, otherwise return `false`.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `s1 = "abc", s2 = "xya"` | `true` | `"ayx"` breaks `"abc"` |
| `s1 = "abe", s2 = "acd"` | `false` |  |
| `s1 = "leetcodee", s2 = "interview"` | `true` |  |

## Constraints
- `s1.length == s2.length`
- `1 <= s1.length <= 10^5`
- Both only contain lowercase English letters
