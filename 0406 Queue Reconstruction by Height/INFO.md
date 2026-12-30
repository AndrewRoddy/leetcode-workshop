# 406. Queue Reconstruction by Height

**Link:** https://leetcode.com/problems/queue-reconstruction-by-height/  
**Difficulty:** Medium  
**Topics:** Array, Binary Indexed Tree, Segment Tree, Sorting

## Question
Some people were standing in a queue, but they've been mixed up. Each `[h, k]` in `people` is someone with height `h` who had exactly `k` people in front of them that were as tall as them or taller.

Return `people` in the order they were standing.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `people = [[7,0],[4,4],[7,1],[5,0],[6,1],[5,2]]` | `[[5,0],[7,0],[5,2],[6,1],[4,4],[7,1]]` | `[4,4]` has 5, 7, 5 and 6 in front |
| `people = [[6,0],[5,0],[4,0],[3,2],[2,2],[1,4]]` | `[[4,0],[5,0],[2,2],[3,2],[1,4],[6,0]]` |  |

## Constraints
- `1 <= people.length <= 2000`
- `0 <= h <= 10^6`
- `0 <= k < people.length`
- There is always an answer
