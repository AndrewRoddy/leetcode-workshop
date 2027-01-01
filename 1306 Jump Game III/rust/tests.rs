use crate::Solution;

#[test]
fn examples() {
    assert_eq!(Solution::can_reach(vec![4, 2, 3, 0, 3, 1, 2], 5), true);
    assert_eq!(Solution::can_reach(vec![4, 2, 3, 0, 3, 1, 2], 0), true);
    assert_eq!(Solution::can_reach(vec![3, 0, 2, 1, 2], 2), false);
}

#[test]
fn edges() {
    assert_eq!(Solution::can_reach(vec![0], 0), true);
    assert_eq!(Solution::can_reach(vec![1, 1, 1, 1], 0), false); // No zeros
    assert_eq!(Solution::can_reach(vec![2, 1, 1, 0], 0), true);
}

#[test]
fn more_edges() {
    assert_eq!(Solution::can_reach(vec![0, 1], 1), true);
    assert_eq!(Solution::can_reach(vec![1, 0, 1], 2), true); // Has to go left
    assert_eq!(Solution::can_reach(vec![2, 3, 1, 1, 0], 0), true);
    assert_eq!(Solution::can_reach(vec![3, 3, 3, 3, 0, 3], 0), false);
}

#[test]
fn big() {
    // A long walk to the 0 at the end
    let arr: Vec<i32> = (0..1000).map(|i| if i == 999 { 0 } else { 1 }).collect();
    assert_eq!(Solution::can_reach(arr, 0), true);
}

#[test]
fn big_no_way() {
    // Steps of 2 never land on the last spot
    let arr: Vec<i32> = (0..1000).map(|i| if i == 999 { 0 } else { 2 }).collect();
    assert_eq!(Solution::can_reach(arr, 0), false);
}
