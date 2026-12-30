mod linked_list;

use linked_list::{ListNode, make_list};

struct Solution;

impl Solution {
    pub fn is_palindrome(head: Option<Box<ListNode>>) -> bool {
        // code here
        false
    }
}

fn main() {
    println!("{}", Solution::is_palindrome(make_list(&[1, 2, 2, 1])));
}

#[cfg(test)]
mod tests;
