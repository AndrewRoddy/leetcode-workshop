mod tree;

use std::cell::RefCell;
use std::rc::Rc;
use tree::{TreeNode, make_tree};

struct Solution;

impl Solution {
    pub fn diameter_of_binary_tree(root: Option<Rc<RefCell<TreeNode>>>) -> i32 {
        // code here
        0
    }
}

fn main() {
    println!("{}", Solution::diameter_of_binary_tree(make_tree("[1,2,3,4,5]")));
}

#[cfg(test)]
mod tests;
