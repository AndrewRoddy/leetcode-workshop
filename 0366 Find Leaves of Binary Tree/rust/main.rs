mod tree;

use std::cell::RefCell;
use std::rc::Rc;
use tree::{TreeNode, make_tree};

struct Solution;

impl Solution {
    pub fn find_leaves(root: Option<Rc<RefCell<TreeNode>>>) -> Vec<Vec<i32>> {
        // code here
        vec![]
    }
}

fn main() {
    println!("{:?}", Solution::find_leaves(make_tree("[1,2,3,4,5]")));
}

#[cfg(test)]
mod tests;
