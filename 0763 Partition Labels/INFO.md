# 763. Partition Labels

**Link:** https://leetcode.com/problems/partition-labels/  
**Difficulty:** Medium  
**Topics:** Hash Table, Two Pointers, String, Greedy

## Question
Cut the string `s` into as many parts as you can, so that every letter only appears in one part. Joining the parts in order has to give back `s`. Return the length of each part.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `s = "ababcbacadefegdehijhklij"` | `[9,7,8]` | ababcbaca, defegde, hijhklij |
| `s = "eccbbbbdec"` | `[10]` | There's an e near both ends |

## Constraints
- `1 <= s.length <= 500`
- `s` only contains lowercase English letters
