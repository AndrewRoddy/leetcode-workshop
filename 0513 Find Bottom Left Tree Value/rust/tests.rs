use crate::Solution;
use crate::tree::make_tree;

#[test]
fn examples() {
    assert_eq!(Solution::find_bottom_left_value(make_tree("[2,1,3]")), 1);
    assert_eq!(Solution::find_bottom_left_value(make_tree("[1,2,3,4,null,5,6,null,null,7]")), 7);
}

#[test]
fn edges() {
    assert_eq!(Solution::find_bottom_left_value(make_tree("[-1]")), -1);
    assert_eq!(Solution::find_bottom_left_value(make_tree("[1,null,2]")), 2); // Only a right side
    assert_eq!(Solution::find_bottom_left_value(make_tree("[1,2,3,null,4,5]")), 4);
}
