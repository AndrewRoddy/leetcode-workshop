# 929. Unique Email Addresses

**Link:** https://leetcode.com/problems/unique-email-addresses/  
**Difficulty:** Easy  
**Topics:** Array, Hash Table, String

## Question
An email address has a local name, an `@`, and a domain name. Two rules apply to the local name, but not to the domain:

- Dots are ignored, so `a.b@x.com` and `ab@x.com` go to the same place
- Everything after the first `+` is ignored, so `ab+hi@x.com` also goes to `ab@x.com`

Given a list `emails`, return how many different addresses actually receive mail if one is sent to each.

## Examples
| Input | Output | Why |
| --- | --- | --- |
| `emails = ["test.email+alex@leetcode.com","test.e.mail+bob.cathy@leetcode.com","testemail+david@lee.tcode.com"]` | `2` | `testemail@leetcode.com` and `testemail@lee.tcode.com` |
| `emails = ["a@leetcode.com","b@leetcode.com","c@leetcode.com"]` | `3` |  |

## Constraints
- `1 <= emails.length <= 100`
- `1 <= emails[i].length <= 100`
- Emails only contain lowercase letters, `+`, `.` and one `@`
- Local names and domains aren't empty, and local names don't start with `+`
- Domains end in `.com`
