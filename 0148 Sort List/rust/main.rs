mod linked_list;

use linked_list::{ListNode, list_values, make_list};

struct Solution;

impl Solution {
    pub fn sort_list(head: Option<Box<ListNode>>) -> Option<Box<ListNode>> {
        // code here
        None
    }
}

fn main() {
    println!("{:?}", list_values(&Solution::sort_list(make_list(&[4, 2, 1, 3]))));
}

#[cfg(test)]
mod tests;
