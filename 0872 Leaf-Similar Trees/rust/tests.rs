use crate::Solution;
use crate::tree::make_tree;

#[test]
fn examples() {
    assert_eq!(Solution::leaf_similar(make_tree("[3,5,1,6,2,9,8,null,null,7,4]"), make_tree("[3,5,1,6,7,4,2,null,null,null,null,null,null,9,8]")), true);
    assert_eq!(Solution::leaf_similar(make_tree("[1,2,3]"), make_tree("[1,3,2]")), false);
}

#[test]
fn edges() {
    assert_eq!(Solution::leaf_similar(make_tree("[1]"), make_tree("[1]")), true);
    assert_eq!(Solution::leaf_similar(make_tree("[1]"), make_tree("[2]")), false);
    assert_eq!(Solution::leaf_similar(make_tree("[1,2]"), make_tree("[5,null,2]")), true); // Different shapes, same leaf
    assert_eq!(Solution::leaf_similar(make_tree("[1,2,3]"), make_tree("[1,2]")), false); // One has an extra leaf
}
