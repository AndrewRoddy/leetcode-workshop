mod linked_list;

use linked_list::{ListNode, list_values, make_list};

struct Solution;

impl Solution {
    pub fn merge_two_lists(list1: Option<Box<ListNode>>, list2: Option<Box<ListNode>>) -> Option<Box<ListNode>> {
        // code here
        None
    }
}

fn main() {
    println!("{:?}", list_values(&Solution::merge_two_lists(make_list(&[1, 2, 4]), make_list(&[1, 3, 4]))));
}

#[cfg(test)]
mod tests;
