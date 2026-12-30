# 36. Valid Sudoku

**Link:** https://leetcode.com/problems/valid-sudoku/  
**Difficulty:** Medium  
**Topics:** Array, Hash Table, Matrix

## Question
`board` is a 9 x 9 Sudoku board, partly filled in, with `.` for empty squares. Return `true` if no digit is repeated in any row, column, or 3 x 3 box, otherwise return `false`.

Only check the squares that are filled in. The board doesn't have to be solvable.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `board = [["5","3",".",".","7",".",".",".","."],["6",".",".","1","9","5",".",".","."],[".","9","8",".",".",".",".","6","."],["8",".",".",".","6",".",".",".","3"],["4",".",".","8",".","3",".",".","1"],["7",".",".",".","2",".",".",".","6"],[".","6",".",".",".",".","2","8","."],[".",".",".","4","1","9",".",".","5"],[".",".",".",".","8",".",".","7","9"]]` | `true` |  |
| `The same board, with an 8 in the top left corner` | `false` | There's already an 8 in that column, and in that box |

## Constraints
- `board.length == board[i].length == 9`
- `board[i][j]` is `.` or a digit from `1` to `9`
