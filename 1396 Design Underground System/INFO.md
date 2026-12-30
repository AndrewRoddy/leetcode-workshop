# 1396. Design Underground System

**Link:** https://leetcode.com/problems/design-underground-system/  
**Difficulty:** Medium  
**Topics:** Hash Table, String, Design

## Question
Build a class that tracks how long trips on a subway take.

- `checkIn(id, stationName, t)` means customer `id` entered a station at time `t`
- `checkOut(id, stationName, t)` means customer `id` left at a station at time `t`
- `getAverageTime(startStation, endStation)` returns the average time of every trip so far that went directly from `startStation` to `endStation`. Trips in the other direction don't count

Customers are only checked in to one place at a time, and calls arrive in order of time. Answers within `10^-5` of the right one are accepted.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `checkIn(45, "Leyton", 3)` | |  |
| `checkIn(32, "Paradise", 8)` | |  |
| `checkOut(45, "Waterloo", 15)` | | Took 12 |
| `checkOut(32, "Cambridge", 22)` | | Took 14 |
| `getAverageTime("Paradise", "Cambridge")` | `14.0` | One trip |
| `checkIn(10, "Leyton", 24)` | |  |
| `checkOut(10, "Waterloo", 38)` | | Took 14 |
| `getAverageTime("Leyton", "Waterloo")` | `13.0` | (12 + 14) / 2 |

## Constraints
- `1 <= id, t <= 10^6`
- Station names have 1 to 10 letters or digits
- At most `2 * 10^4` calls
- There is always at least one trip to average
