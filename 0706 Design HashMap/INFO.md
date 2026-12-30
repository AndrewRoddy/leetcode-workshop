# 706. Design HashMap

**Link:** https://leetcode.com/problems/design-hashmap/  
**Difficulty:** Easy  
**Topics:** Array, Hash Table, Linked List, Design, Hash Function

## Question
Build a hash map without using the one built into the language.

- `MyHashMap()` starts it off empty
- `put(key, value)` stores the pair, replacing the value if the key is already there
- `get(key)` returns the value for the key, or `-1` if it isn't there
- `remove(key)` removes the key and its value, if it's there

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `put(1, 1)` | |  |
| `put(2, 2)` | |  |
| `get(1)` | `1` |  |
| `get(3)` | `-1` | 3 isn't in the map |
| `put(2, 1)` | | Replaces the old value |
| `get(2)` | `1` |  |
| `remove(2)` | |  |
| `get(2)` | `-1` | It was removed |

## Constraints
- `0 <= key, value <= 10^6`
- At most `10^4` calls to `put`, `get` and `remove`
