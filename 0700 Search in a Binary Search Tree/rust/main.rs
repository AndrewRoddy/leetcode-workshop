mod tree;

use std::cell::RefCell;
use std::rc::Rc;
use tree::{TreeNode, make_tree, tree_string};

struct Solution;

impl Solution {
    pub fn search_bst(root: Option<Rc<RefCell<TreeNode>>>, val: i32) -> Option<Rc<RefCell<TreeNode>>> {
        // code here
        None
    }
}

fn main() {
    println!("{}", tree_string(&Solution::search_bst(make_tree("[4,2,7,1,3]"), 2)));
}

#[cfg(test)]
mod tests;
