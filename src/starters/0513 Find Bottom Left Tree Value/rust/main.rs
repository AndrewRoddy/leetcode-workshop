mod tree;

use std::cell::RefCell;
use std::rc::Rc;
use tree::{TreeNode, make_tree};

struct Solution;

impl Solution {
    pub fn find_bottom_left_value(root: Option<Rc<RefCell<TreeNode>>>) -> i32 {
        // code here
        0
    }
}

fn main() {
    println!("{}", Solution::find_bottom_left_value(make_tree("[2,1,3]")));
}

#[cfg(test)]
mod tests;
