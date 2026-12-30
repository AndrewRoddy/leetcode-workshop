# 1306. Jump Game III

**Link:** https://leetcode.com/problems/jump-game-iii/  
**Difficulty:** Medium  
**Topics:** Array, Depth-First Search, Breadth-First Search

## Question
You start at index `start` of the array `arr`. From index `i` you can jump forward or back by exactly `arr[i]`, as long as you stay inside the array. Return `true` if you can reach any index holding a `0`, otherwise return `false`.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `arr = [4,2,3,0,3,1,2], start = 5` | `true` | Index 5 -> 4 -> 1 -> 3 |
| `arr = [4,2,3,0,3,1,2], start = 0` | `true` | Index 0 -> 4 -> 1 -> 3 |
| `arr = [3,0,2,1,2], start = 2` | `false` |  |

## Constraints
- `1 <= arr.length <= 5 * 10^4`
- `0 <= arr[i] < arr.length`
- `0 <= start < arr.length`
