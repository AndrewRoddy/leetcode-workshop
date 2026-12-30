use crate::Solution;
use crate::tree::make_tree;

#[test]
fn examples() {
    assert_eq!(Solution::sum_numbers(make_tree("[1,2,3]")), 25);
    assert_eq!(Solution::sum_numbers(make_tree("[4,9,0,5,1]")), 1026);
}

#[test]
fn edges() {
    assert_eq!(Solution::sum_numbers(make_tree("[0]")), 0);
    assert_eq!(Solution::sum_numbers(make_tree("[7]")), 7);
    assert_eq!(Solution::sum_numbers(make_tree("[0,1]")), 1); // Starts with a 0
    assert_eq!(Solution::sum_numbers(make_tree("[1,2,null,3,null,4]")), 1234);
}
