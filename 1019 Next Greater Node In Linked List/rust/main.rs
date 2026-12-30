mod linked_list;

use linked_list::{ListNode, make_list};

struct Solution;

impl Solution {
    pub fn next_larger_nodes(head: Option<Box<ListNode>>) -> Vec<i32> {
        // code here
        vec![]
    }
}

fn main() {
    println!("{:?}", Solution::next_larger_nodes(make_list(&[2, 1, 5])));
}

#[cfg(test)]
mod tests;
