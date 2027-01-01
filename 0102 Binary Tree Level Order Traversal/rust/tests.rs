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

#[test]
fn more_edges() {
    assert_eq!(Solution::level_order(make_tree("[1,2,3,4,5,6,7]")), vec![vec![1], vec![2, 3], vec![4, 5, 6, 7]]);
    assert_eq!(Solution::level_order(make_tree("[0,-1,null,null,2]")), vec![vec![0], vec![-1], vec![2]]);
}

#[test]
fn long_chain() {
    let mut values = "0".to_string();
    for i in 1..1000 {
        values += &format!(",null,{i}");
    }
    let expected: Vec<Vec<i32>> = (0..1000).map(|i| vec![i]).collect();
    // assert_eq would print both in full
    assert!(Solution::level_order(make_tree(&values)) == expected);
}
