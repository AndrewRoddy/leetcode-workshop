use crate::Solution;
use crate::tree::make_tree;

#[test]
fn examples() {
    assert_eq!(Solution::kth_smallest(make_tree("[3,1,4,null,2]"), 1), 1);
    assert_eq!(Solution::kth_smallest(make_tree("[5,3,6,2,4,null,null,1]"), 3), 3);
}

#[test]
fn edges() {
    assert_eq!(Solution::kth_smallest(make_tree("[7]"), 1), 7);
    assert_eq!(Solution::kth_smallest(make_tree("[5,3,6,2,4,null,null,1]"), 6), 6); // The largest
    assert_eq!(Solution::kth_smallest(make_tree("[1,null,2,null,3]"), 2), 2);
}
