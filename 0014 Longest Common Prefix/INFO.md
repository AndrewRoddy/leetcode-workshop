# 14. Longest Common Prefix

**Link:** https://leetcode.com/problems/longest-common-prefix/  
**Difficulty:** Easy  
**Topics:** Array, String, Trie

## Question
Return the longest string that every string in the array `strs` starts with. If they have nothing in common, return `""`.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `strs = ["flower","flow","flight"]` | `"fl"` |  |
| `strs = ["dog","racecar","car"]` | `""` | They start with different letters |

## Constraints
- `1 <= strs.length <= 200`
- `0 <= strs[i].length <= 200`
- Strings only contain lowercase English letters
