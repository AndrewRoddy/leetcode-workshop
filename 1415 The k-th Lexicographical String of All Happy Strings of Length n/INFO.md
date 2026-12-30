# 1415. The k-th Lexicographical String of All Happy Strings of Length n

**Link:** https://leetcode.com/problems/the-k-th-lexicographical-string-of-all-happy-strings-of-length-n/  
**Difficulty:** Medium  
**Topics:** String, Backtracking

## Question
A happy string only uses the letters `a`, `b` and `c`, and never has the same letter twice in a row.

Picture every happy string of length `n` in alphabetical order. Return the `k`th one, counting from 1, or `""` if there are fewer than `k`.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `n = 1, k = 3` | `"c"` | The list is a, b, c |
| `n = 1, k = 4` | `""` | There are only 3 |
| `n = 3, k = 9` | `"cab"` | aba, abc, aca, acb, bab, bac, bca, bcb, **cab**, ... |

## Constraints
- `1 <= n <= 10`
- `1 <= k <= 100`
