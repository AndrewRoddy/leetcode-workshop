# 1656. Design an Ordered Stream

**Link:** https://leetcode.com/problems/design-an-ordered-stream/  
**Difficulty:** Easy  
**Topics:** Array, Hash Table, Design, Data Stream

## Question
There are `n` pairs of an id and a value, with ids from `1` to `n`. They arrive in any order, but have to be handed out in order of id.

Build a class `OrderedStream`:

- `OrderedStream(n)` sets up a stream for `n` values
- `insert(idKey, value)` stores the pair, then returns the longest list of values that can be handed out next. That list starts at the first id that hasn't been handed out yet, and stops at the first id that hasn't arrived

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `OrderedStream(5)` | |  |
| `insert(3, "ccccc")` | `[]` | Still waiting for 1 |
| `insert(1, "aaaaa")` | `["aaaaa"]` | Now waiting for 2 |
| `insert(2, "bbbbb")` | `["bbbbb","ccccc"]` | 3 was already here |
| `insert(5, "eeeee")` | `[]` | Waiting for 4 |
| `insert(4, "ddddd")` | `["ddddd","eeeee"]` | 5 was already here |

## Constraints
- `1 <= n <= 1000`
- `1 <= id <= n`
- `value.length == 5`, lowercase letters only
- Every `insert` has a different `id`
- `insert` is called exactly `n` times
