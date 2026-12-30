# 997. Find the Town Judge

**Link:** https://leetcode.com/problems/find-the-town-judge/  
**Difficulty:** Easy  
**Topics:** Array, Hash Table, Graph

## Question
A town has `n` people, numbered `1` to `n`, and one of them might be the judge. The judge trusts nobody, and everyone else trusts the judge.

Each `[a, b]` in `trust` means that person `a` trusts person `b`. Return the judge's number, or `-1` if there isn't one.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `n = 2, trust = [[1,2]]` | `2` |  |
| `n = 3, trust = [[1,3],[2,3]]` | `3` |  |
| `n = 3, trust = [[1,3],[2,3],[3,1]]` | `-1` | 3 trusts someone |

## Constraints
- `1 <= n <= 1000`
- `0 <= trust.length <= 10^4`
- Every pair in `trust` is different
- Nobody trusts themselves
