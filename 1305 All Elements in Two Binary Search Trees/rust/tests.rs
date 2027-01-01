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

#[test]
fn more_edges() {
    assert_eq!(Solution::get_all_elements(make_tree("[0]"), make_tree("[0]")), vec![0, 0]); // The same number in both
    assert_eq!(Solution::get_all_elements(make_tree("[5,1,9]"), make_tree("[6,2,7]")), vec![1, 2, 5, 6, 7, 9]);
}

#[test]
fn long_chains() {
    // 1000 nodes each. One has the even numbers, the other has the odd ones
    let mut values1 = "0".to_string();
    for i in 1..1000 {
        values1 += &format!(",null,{}", i * 2);
    }
    let mut values2 = "1".to_string();
    for i in 1..1000 {
        values2 += &format!(",null,{}", i * 2 + 1);
    }
    let expected: Vec<i32> = (0..2000).collect();
    // assert_eq would print both in full
    assert!(Solution::get_all_elements(make_tree(&values1), make_tree(&values2)) == expected);
}
