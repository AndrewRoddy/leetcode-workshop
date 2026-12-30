mod tree;

use std::cell::RefCell;
use std::rc::Rc;
use tree::{TreeNode, make_tree};

struct Solution;

impl Solution {
    pub fn sum_root_to_leaf(root: Option<Rc<RefCell<TreeNode>>>) -> i32 {
        // code here
        0
    }
}

fn main() {
    println!("{}", Solution::sum_root_to_leaf(make_tree("[1,0,1,0,1,0,1]")));
}

#[cfg(test)]
mod tests;
