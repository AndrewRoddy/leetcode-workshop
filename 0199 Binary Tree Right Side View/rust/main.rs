mod tree;

use std::cell::RefCell;
use std::rc::Rc;
use tree::{TreeNode, make_tree};

struct Solution;

impl Solution {
    pub fn right_side_view(root: Option<Rc<RefCell<TreeNode>>>) -> Vec<i32> {
        // code here
        vec![]
    }
}

fn main() {
    println!("{:?}", Solution::right_side_view(make_tree("[1,2,3,null,5,null,4]")));
}

#[cfg(test)]
mod tests;
