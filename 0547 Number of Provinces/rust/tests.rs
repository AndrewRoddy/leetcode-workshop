use crate::Solution;

#[test]
fn examples() {
    assert_eq!(Solution::find_circle_num(vec![vec![1, 1, 0], vec![1, 1, 0], vec![0, 0, 1]]), 2);
    assert_eq!(Solution::find_circle_num(vec![vec![1, 0, 0], vec![0, 1, 0], vec![0, 0, 1]]), 3);
}

#[test]
fn edges() {
    assert_eq!(Solution::find_circle_num(vec![vec![1]]), 1);
    assert_eq!(Solution::find_circle_num(vec![vec![1, 0, 0, 1], vec![0, 1, 1, 0], vec![0, 1, 1, 1], vec![1, 0, 1, 1]]), 1); // 0 reaches 1 through 3 and 2
    assert_eq!(Solution::find_circle_num(vec![vec![1, 1], vec![1, 1]]), 1);
}

#[test]
fn more_edges() {
    assert_eq!(Solution::find_circle_num(vec![vec![1, 0, 1], vec![0, 1, 0], vec![1, 0, 1]]), 2);
    assert_eq!(Solution::find_circle_num(vec![vec![1, 1, 0, 0], vec![1, 1, 0, 0], vec![0, 0, 1, 1], vec![0, 0, 1, 1]]), 2);
}

#[test]
fn biggest() {
    // 200 cities, the most LeetCode allows. None are connected
    let is_connected: Vec<Vec<i32>> = (0..200).map(|row| (0..200).map(|column| if row == column { 1 } else { 0 }).collect()).collect();
    assert_eq!(Solution::find_circle_num(is_connected), 200);
}

#[test]
fn biggest_line() {
    // Each city is only connected to the ones next to it
    let is_connected: Vec<Vec<i32>> = (0..200).map(|row| (0..200).map(|column| if row - column < 2 && column - row < 2 { 1 } else { 0 }).collect()).collect();
    assert_eq!(Solution::find_circle_num(is_connected), 1);
}
