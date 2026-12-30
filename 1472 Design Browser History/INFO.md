# 1472. Design Browser History

**Link:** https://leetcode.com/problems/design-browser-history/  
**Difficulty:** Medium  
**Topics:** Array, Linked List, Stack, Design, Doubly-Linked List, Data Stream

## Question
Build the history of a browser with one tab.

- `BrowserHistory(homepage)` starts on the homepage
- `visit(url)` goes to `url` from the current page, and clears any forward history
- `back(steps)` goes back that many pages, or as far as it can, and returns the page you end up on
- `forward(steps)` goes forward that many pages, or as far as it can, and returns the page you end up on

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `BrowserHistory("leetcode.com")` | |  |
| `visit("google.com")` | |  |
| `visit("facebook.com")` | |  |
| `visit("youtube.com")` | |  |
| `back(1)` | `"facebook.com"` |  |
| `back(1)` | `"google.com"` |  |
| `forward(1)` | `"facebook.com"` |  |
| `visit("linkedin.com")` | | youtube.com is cleared |
| `forward(2)` | `"linkedin.com"` | Nothing ahead |
| `back(2)` | `"google.com"` |  |
| `back(7)` | `"leetcode.com"` | Only 1 page to go back |

## Constraints
- `1 <= homepage.length, url.length <= 20`
- `1 <= steps <= 100`
- URLs only contain `.` and lowercase letters
- At most 5000 calls
