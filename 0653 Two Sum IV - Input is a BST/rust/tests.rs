use crate::Solution;
use crate::tree::make_tree;

#[test]
fn examples() {
    assert_eq!(Solution::find_target(make_tree("[5,3,6,2,4,null,7]"), 9), true);
    assert_eq!(Solution::find_target(make_tree("[5,3,6,2,4,null,7]"), 28), false);
}

#[test]
fn edges() {
    assert_eq!(Solution::find_target(make_tree("[1]"), 2), false); // Can't use the 1 twice
    assert_eq!(Solution::find_target(make_tree("[2,1,3]"), 4), true);
    assert_eq!(Solution::find_target(make_tree("[2,1,3]"), 6), false);
    assert_eq!(Solution::find_target(make_tree("[0,-2,3]"), 1), true);
}
