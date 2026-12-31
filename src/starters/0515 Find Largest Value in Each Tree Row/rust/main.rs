mod tree;

use std::cell::RefCell;
use std::rc::Rc;
use tree::{TreeNode, make_tree};

struct Solution;

impl Solution {
    pub fn largest_values(root: Option<Rc<RefCell<TreeNode>>>) -> Vec<i32> {
        // code here
        vec![]
    }
}

fn main() {
    println!("{:?}", Solution::largest_values(make_tree("[1,3,2,5,3,null,9]")));
}

#[cfg(test)]
mod tests;
