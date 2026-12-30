mod linked_list;

use linked_list::{ListNode, list_values, make_list};

struct Solution;

impl Solution {
    pub fn split_list_to_parts(head: Option<Box<ListNode>>, k: i32) -> Vec<Option<Box<ListNode>>> {
        // code here
        vec![]
    }
}

fn main() {
    for part in Solution::split_list_to_parts(make_list(&[1, 2, 3]), 5) {
        println!("{:?}", list_values(&part));
    }
}

#[cfg(test)]
mod tests;
