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

#[test]
fn more_edges() {
    assert_eq!(Solution::largest_values(make_tree("[-2147483648]")), vec![-2147483648]); // The smallest number allowed
    assert_eq!(Solution::largest_values(make_tree("[5,4,6,9,null,null,1]")), vec![5, 6, 9]);
    assert_eq!(Solution::largest_values(make_tree("[1,-9,-8,-7,-6]")), vec![1, -8, -6]);
}

#[test]
fn big() {
    // A full tree with 13 levels
    let values = (0..8191).map(|i| i.to_string()).collect::<Vec<_>>().join(",");
    assert_eq!(Solution::largest_values(make_tree(&values)), vec![0, 2, 6, 14, 30, 62, 126, 254, 510, 1022, 2046, 4094, 8190]);
}

#[test]
fn long_chain() {
    let mut values = "0".to_string();
    for i in 1..1000 {
        values += &format!(",null,{}", 0 - i);
    }
    let expected: Vec<i32> = (0..1000).map(|i| 0 - i).collect();
    // assert_eq would print both in full
    assert!(Solution::largest_values(make_tree(&values)) == expected);
}
