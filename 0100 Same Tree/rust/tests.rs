use crate::Solution;
use crate::tree::make_tree;

#[test]
fn examples() {
    assert_eq!(Solution::is_same_tree(make_tree("[1,2,3]"), make_tree("[1,2,3]")), true);
    assert_eq!(Solution::is_same_tree(make_tree("[1,2]"), make_tree("[1,null,2]")), false);
    assert_eq!(Solution::is_same_tree(make_tree("[1,2,1]"), make_tree("[1,1,2]")), false);
}

#[test]
fn edges() {
    assert_eq!(Solution::is_same_tree(make_tree("[]"), make_tree("[]")), true);
    assert_eq!(Solution::is_same_tree(make_tree("[]"), make_tree("[0]")), false);
    assert_eq!(Solution::is_same_tree(make_tree("[1]"), make_tree("[1,2]")), false);
    assert_eq!(Solution::is_same_tree(make_tree("[1,2,3,null,4]"), make_tree("[1,2,3,null,5]")), false); // Only the last node differs
}
