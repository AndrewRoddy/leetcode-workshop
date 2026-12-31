mod tree;

use std::cell::RefCell;
use std::rc::Rc;
use tree::{TreeNode, make_tree};

struct Solution;

impl Solution {
    pub fn average_of_levels(root: Option<Rc<RefCell<TreeNode>>>) -> Vec<f64> {
        // code here
        vec![]
    }
}

fn main() {
    println!("{:?}", Solution::average_of_levels(make_tree("[3,9,20,null,null,15,7]")));
}

#[cfg(test)]
mod tests;
