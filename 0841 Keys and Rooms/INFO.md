# 841. Keys and Rooms

**Link:** https://leetcode.com/problems/keys-and-rooms/  
**Difficulty:** Medium  
**Topics:** Depth-First Search, Breadth-First Search, Graph

## Question
There are `n` rooms, numbered `0` to `n - 1`, and all of them are locked except room `0`. `rooms[i]` lists the keys inside room `i`, and each key opens the room with that number. Return `true` if you can visit every room, otherwise return `false`.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `rooms = [[1],[2],[3],[]]` | `true` | Each room has the key to the next |
| `rooms = [[1,3],[3,0,1],[2],[0]]` | `false` | The key to room 2 is locked inside it |

## Constraints
- `n == rooms.length`
- `2 <= n <= 1000`
- `0 <= rooms[i].length <= 1000`
- At most 3000 keys in total
- No room has the same key twice
