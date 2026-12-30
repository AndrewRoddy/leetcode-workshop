# 529. Minesweeper

**Link:** https://leetcode.com/problems/minesweeper/  
**Difficulty:** Medium  
**Topics:** Array, Depth-First Search, Breadth-First Search, Matrix

## Question
Play one click of Minesweeper. Each square of `board` is one of these:

| Square | Meaning |
| --- | --- |
| `M` | A mine that hasn't been revealed |
| `E` | An empty square that hasn't been revealed |
| `B` | A revealed square with no mines around it |
| `1` to `8` | A revealed square with that many mines around it |
| `X` | A mine that was clicked |

`click` is the `[row, column]` being clicked, which is always an `M` or an `E`. Return the board after these rules:

- Clicking an `M` changes it to `X`, and the game is over
- Clicking an `E` with mines next to it changes it to the number of mines
- Clicking an `E` with no mines next to it changes it to `B`, then reveals every square around it the same way

Squares touch in all 8 directions, including diagonally.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `board = [["E","E","E","E","E"],["E","E","M","E","E"],["E","E","E","E","E"],["E","E","E","E","E"]], click = [3,0]` | `[["B","1","E","1","B"],["B","1","M","1","B"],["B","1","1","1","B"],["B","B","B","B","B"]]` | The E above the mine is never reached |
| `board = [["B","1","E","1","B"],["B","1","M","1","B"],["B","1","1","1","B"],["B","B","B","B","B"]], click = [1,2]` | `[["B","1","E","1","B"],["B","1","X","1","B"],["B","1","1","1","B"],["B","B","B","B","B"]]` | Clicked the mine |

## Constraints
- `m == board.length`, `n == board[i].length`
- `1 <= m, n <= 50`
- `click` is on the board
