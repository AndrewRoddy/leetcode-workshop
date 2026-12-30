use crate::Solution;
use crate::tree::make_tree;

#[test]
fn examples() {
    assert_eq!(Solution::get_all_elements(make_tree("[2,1,4]"), make_tree("[1,0,3]")), vec![0, 1, 1, 2, 3, 4]);
    assert_eq!(Solution::get_all_elements(make_tree("[1,null,8]"), make_tree("[8,1]")), vec![1, 1, 8, 8]);
}

#[test]
fn edges() {
    assert_eq!(Solution::get_all_elements(make_tree("[]"), make_tree("[]")), Vec::<i32>::new());
    assert_eq!(Solution::get_all_elements(make_tree("[]"), make_tree("[5,1,7]")), vec![1, 5, 7]);
    assert_eq!(Solution::get_all_elements(make_tree("[0,-10,10]"), make_tree("[]")), vec![-10, 0, 10]);
    assert_eq!(Solution::get_all_elements(make_tree("[2,1,3]"), make_tree("[5,4,6]")), vec![1, 2, 3, 4, 5, 6]);
}
