# 1899. Merge Triplets to Form Target Triplet

**Link:** https://leetcode.com/problems/merge-triplets-to-form-target-triplet/  
**Difficulty:** Medium  
**Topics:** Array, Greedy

## Question
`triplets` is a list of triplets, each with three numbers. You can pick any two of them and replace one with the larger number at each position, as many times as you like. So merging `[2,5,3]` with `[1,7,5]` gives `[2,7,5]`.

Return `true` if you can end up with `target` as one of the triplets, otherwise return `false`.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `triplets = [[2,5,3],[1,8,4],[1,7,5]], target = [2,7,5]` | `true` | Merge the first and last |
| `triplets = [[3,4,5],[4,5,6]], target = [3,2,5]` | `false` | There's no 2 |
| `triplets = [[2,5,3],[2,3,4],[1,2,5],[5,2,3]], target = [5,5,5]` | `true` | Merge the first, third and last |

## Constraints
- `1 <= triplets.length <= 10^5`
- `triplets[i].length == target.length == 3`
- `1 <= triplets[i][j], target[j] <= 1000`
