# 1338. Reduce Array Size to The Half

**Link:** https://leetcode.com/problems/reduce-array-size-to-the-half/  
**Difficulty:** Medium  
**Topics:** Array, Hash Table, Greedy, Sorting, Heap (Priority Queue)

## Question
Choose some numbers, then remove every copy of them from the array `arr`. Return the fewest numbers you need to choose to remove at least half of the array.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `arr = [3,3,3,3,5,5,5,2,2,7]` | `2` | Choosing 3 and 7 removes 5 of the 10 |
| `arr = [7,7,7,7,7,7]` | `1` |  |

## Constraints
- `2 <= arr.length <= 10^5`
- `arr.length` is even
- `1 <= arr[i] <= 10^5`
