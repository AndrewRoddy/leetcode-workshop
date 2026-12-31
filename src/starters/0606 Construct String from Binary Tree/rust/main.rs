mod tree;

use std::cell::RefCell;
use std::rc::Rc;
use tree::{TreeNode, make_tree};

struct Solution;

impl Solution {
    pub fn tree2str(root: Option<Rc<RefCell<TreeNode>>>) -> String {
        // code here
        String::new()
    }
}

fn main() {
    println!("{}", Solution::tree2str(make_tree("[1,2,3,4]")));
}

#[cfg(test)]
mod tests;
