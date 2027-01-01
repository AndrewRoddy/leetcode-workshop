use crate::{Node, Solution};

fn leaf(val: i32) -> Node {
    Node::new(val, vec![])
}

#[test]
fn examples() {
    let three = Node::new(3, vec![leaf(5), leaf(6)]);
    assert_eq!(Solution::max_depth(Some(Node::new(1, vec![three, leaf(2), leaf(4)]))), 3);
    assert_eq!(Solution::max_depth(Some(leaf(1))), 1);
}

#[test]
fn edges() {
    assert_eq!(Solution::max_depth(None), 0);
    assert_eq!(Solution::max_depth(Some(Node::new(1, vec![leaf(2), leaf(3), leaf(4)]))), 2);
}

#[test]
fn long_chain() {
    let mut chain = leaf(1);
    for i in 2..=1000 {
        chain = Node::new(i, vec![chain]);
    }
    assert_eq!(Solution::max_depth(Some(chain)), 1000);
}

#[test]
fn deepest_on_the_right() {
    // The deepest one isn't under the first child
    let four = Node::new(4, vec![Node::new(5, vec![leaf(6)])]);
    assert_eq!(Solution::max_depth(Some(Node::new(1, vec![leaf(2), leaf(3), four]))), 4);
}

#[test]
fn widest() {
    // 10,000 nodes, the most LeetCode allows. All but the first are on one level
    let children = (0..9999).map(leaf).collect();
    assert_eq!(Solution::max_depth(Some(Node::new(1, children))), 2);
}
