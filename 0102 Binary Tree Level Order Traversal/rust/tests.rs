use crate::Solution;
use crate::tree::make_tree;

#[test]
fn examples() {
    assert_eq!(Solution::level_order(make_tree("[3,9,20,null,null,15,7]")), vec![vec![3], vec![9, 20], vec![15, 7]]);
    assert_eq!(Solution::level_order(make_tree("[1]")), vec![vec![1]]);
    assert_eq!(Solution::level_order(make_tree("[]")), Vec::<Vec<i32>>::new());
}

#[test]
fn edges() {
    assert_eq!(Solution::level_order(make_tree("[1,2,3,4,null,null,5]")), vec![vec![1], vec![2, 3], vec![4, 5]]); // 4 and 5 have different parents
    assert_eq!(Solution::level_order(make_tree("[1,null,2,null,3]")), vec![vec![1], vec![2], vec![3]]);
}
