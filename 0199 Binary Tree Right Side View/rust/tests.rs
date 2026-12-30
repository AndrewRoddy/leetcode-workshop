use crate::Solution;
use crate::tree::make_tree;

#[test]
fn examples() {
    assert_eq!(Solution::right_side_view(make_tree("[1,2,3,null,5,null,4]")), vec![1, 3, 4]);
    assert_eq!(Solution::right_side_view(make_tree("[1,2,3,4,null,null,null,5]")), vec![1, 3, 4, 5]);
    assert_eq!(Solution::right_side_view(make_tree("[1,null,3]")), vec![1, 3]);
    assert_eq!(Solution::right_side_view(make_tree("[]")), Vec::<i32>::new());
}

#[test]
fn edges() {
    assert_eq!(Solution::right_side_view(make_tree("[1,2]")), vec![1, 2]);
    assert_eq!(Solution::right_side_view(make_tree("[1,2,3,4,5]")), vec![1, 3, 5]);
}
