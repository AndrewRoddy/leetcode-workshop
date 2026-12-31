mod tree;

use std::cell::RefCell;
use std::rc::Rc;
use tree::{TreeNode, make_tree};

struct Solution;

impl Solution {
    pub fn sum_numbers(root: Option<Rc<RefCell<TreeNode>>>) -> i32 {
        // code here
        0
    }
}

fn main() {
    println!("{}", Solution::sum_numbers(make_tree("[1,2,3]")));
}

#[cfg(test)]
mod tests;
