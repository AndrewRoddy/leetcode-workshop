struct Solution;

/// LeetCode doesn't offer this question in Rust, so this is the closest match to its node
#[allow(dead_code)]
pub struct Node {
    pub val: i32,
    pub children: Vec<Node>,
}

impl Node {
    pub fn new(val: i32, children: Vec<Node>) -> Self {
        Node { val, children }
    }
}

impl Solution {
    pub fn max_depth(root: Option<Node>) -> i32 {
        // code here
        0
    }
}

fn main() {
    let three = Node::new(3, vec![Node::new(5, vec![]), Node::new(6, vec![])]);
    let root = Node::new(1, vec![three, Node::new(2, vec![]), Node::new(4, vec![])]);
    println!("{}", Solution::max_depth(Some(root)));
}

#[cfg(test)]
mod tests;
