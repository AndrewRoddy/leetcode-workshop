mod linked_list;

use linked_list::{ListNode, list_values, make_list};

struct Solution;

impl Solution {
    pub fn swap_pairs(head: Option<Box<ListNode>>) -> Option<Box<ListNode>> {
        // code here
        None
    }
}

fn main() {
    println!("{:?}", list_values(&Solution::swap_pairs(make_list(&[1, 2, 3, 4]))));
}

#[cfg(test)]
mod tests;
