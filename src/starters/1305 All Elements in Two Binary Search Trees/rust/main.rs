mod tree;

use std::cell::RefCell;
use std::rc::Rc;
use tree::{TreeNode, make_tree};

struct Solution;

impl Solution {
    pub fn get_all_elements(root1: Option<Rc<RefCell<TreeNode>>>, root2: Option<Rc<RefCell<TreeNode>>>) -> Vec<i32> {
        // code here
        vec![]
    }
}

fn main() {
    println!("{:?}", Solution::get_all_elements(make_tree("[2,1,4]"), make_tree("[1,0,3]")));
}

#[cfg(test)]
mod tests;
