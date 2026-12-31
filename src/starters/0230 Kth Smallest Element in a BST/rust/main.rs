mod tree;

use std::cell::RefCell;
use std::rc::Rc;
use tree::{TreeNode, make_tree};

struct Solution;

impl Solution {
    pub fn kth_smallest(root: Option<Rc<RefCell<TreeNode>>>, k: i32) -> i32 {
        // code here
        0
    }
}

fn main() {
    println!("{}", Solution::kth_smallest(make_tree("[3,1,4,null,2]"), 1));
}

#[cfg(test)]
mod tests;
