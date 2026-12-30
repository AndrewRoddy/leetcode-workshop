mod tree;

use std::cell::RefCell;
use std::rc::Rc;
use tree::{TreeNode, make_tree, tree_string};

struct Solution;

impl Solution {
    pub fn prune_tree(root: Option<Rc<RefCell<TreeNode>>>) -> Option<Rc<RefCell<TreeNode>>> {
        // code here
        None
    }
}

fn main() {
    println!("{}", tree_string(&Solution::prune_tree(make_tree("[1,null,0,0,1]"))));
}

#[cfg(test)]
mod tests;
