mod tree;

use std::cell::RefCell;
use std::rc::Rc;
use tree::{TreeNode, make_tree};

struct Solution;

impl Solution {
    pub fn is_same_tree(p: Option<Rc<RefCell<TreeNode>>>, q: Option<Rc<RefCell<TreeNode>>>) -> bool {
        // code here
        false
    }
}

fn main() {
    println!("{}", Solution::is_same_tree(make_tree("[1,2,3]"), make_tree("[1,2,3]")));
}

#[cfg(test)]
mod tests;
