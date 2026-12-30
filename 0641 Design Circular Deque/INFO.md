# 641. Design Circular Deque

**Link:** https://leetcode.com/problems/design-circular-deque/  
**Difficulty:** Medium  
**Topics:** Array, Linked List, Design, Queue

## Question
Build a deque: a queue where you can add and remove from both ends. It can only hold a set number of values.

- `MyCircularDeque(k)` sets up an empty deque that holds up to `k` values
- `insertFront(value)` and `insertLast(value)` add to either end. They return `false` if it's full, otherwise `true`
- `deleteFront()` and `deleteLast()` remove from either end. They return `false` if it's empty, otherwise `true`
- `getFront()` and `getRear()` return the value at either end, or `-1` if it's empty
- `isEmpty()` and `isFull()` return `true` or `false`

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `MyCircularDeque(3)` | |  |
| `insertLast(1)` | `true` |  |
| `insertLast(2)` | `true` |  |
| `insertFront(3)` | `true` | Now 3, 1, 2 |
| `insertFront(4)` | `false` | Already full |
| `getRear()` | `2` |  |
| `isFull()` | `true` |  |
| `deleteLast()` | `true` | Now 3, 1 |
| `insertFront(4)` | `true` | Now 4, 3, 1 |
| `getFront()` | `4` |  |

## Constraints
- `1 <= k <= 1000`
- `0 <= value <= 1000`
- At most 2000 calls
