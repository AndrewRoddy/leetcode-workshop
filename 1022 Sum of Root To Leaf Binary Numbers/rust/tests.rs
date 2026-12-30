use crate::Solution;
use crate::tree::make_tree;

#[test]
fn examples() {
    assert_eq!(Solution::sum_root_to_leaf(make_tree("[1,0,1,0,1,0,1]")), 22);
    assert_eq!(Solution::sum_root_to_leaf(make_tree("[0]")), 0);
}

#[test]
fn edges() {
    assert_eq!(Solution::sum_root_to_leaf(make_tree("[1]")), 1);
    assert_eq!(Solution::sum_root_to_leaf(make_tree("[1,1]")), 3); // Only one leaf
    assert_eq!(Solution::sum_root_to_leaf(make_tree("[1,null,0]")), 2);
    assert_eq!(Solution::sum_root_to_leaf(make_tree("[0,1,0,null,1]")), 3); // Starts with a 0
}
