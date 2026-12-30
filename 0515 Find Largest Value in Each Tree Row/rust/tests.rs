use crate::Solution;
use crate::tree::make_tree;

#[test]
fn examples() {
    assert_eq!(Solution::largest_values(make_tree("[1,3,2,5,3,null,9]")), vec![1, 3, 9]);
    assert_eq!(Solution::largest_values(make_tree("[1,2,3]")), vec![1, 3]);
}

#[test]
fn edges() {
    assert_eq!(Solution::largest_values(make_tree("[]")), Vec::<i32>::new());
    assert_eq!(Solution::largest_values(make_tree("[-5]")), vec![-5]);
    assert_eq!(Solution::largest_values(make_tree("[0,-3,-1]")), vec![0, -1]); // A row of negatives
}
