mod tree;

use std::cell::RefCell;
use std::rc::Rc;
use tree::{TreeNode, make_tree};

struct Solution;

impl Solution {
    pub fn find_target(root: Option<Rc<RefCell<TreeNode>>>, k: i32) -> bool {
        // code here
        false
    }
}

fn main() {
    println!("{}", Solution::find_target(make_tree("[5,3,6,2,4,null,7]"), 9));
}

#[cfg(test)]
mod tests;
