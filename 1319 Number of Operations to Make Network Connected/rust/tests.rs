use crate::Solution;

#[test]
fn examples() {
    assert_eq!(Solution::make_connected(4, vec![vec![0, 1], vec![0, 2], vec![1, 2]]), 1);
    assert_eq!(Solution::make_connected(6, vec![vec![0, 1], vec![0, 2], vec![0, 3], vec![1, 2], vec![1, 3]]), 2);
    assert_eq!(Solution::make_connected(6, vec![vec![0, 1], vec![0, 2], vec![0, 3], vec![1, 2]]), -1);
}

#[test]
fn edges() {
    assert_eq!(Solution::make_connected(2, vec![vec![0, 1]]), 0); // Already connected
    assert_eq!(Solution::make_connected(5, vec![vec![0, 1], vec![0, 2], vec![3, 4], vec![2, 3]]), 0);
    assert_eq!(Solution::make_connected(3, vec![vec![0, 1]]), -1);
}

#[test]
fn more_edges() {
    assert_eq!(Solution::make_connected(6, vec![vec![0, 1], vec![0, 2], vec![3, 4], vec![3, 5], vec![4, 5]]), 1); // The spare cable is in the second group
    assert_eq!(Solution::make_connected(5, vec![vec![0, 1], vec![0, 2], vec![1, 2]]), -1); // One short
    assert_eq!(Solution::make_connected(4, vec![vec![2, 3], vec![1, 2], vec![1, 3]]), 1); // 0 has no cables
}

#[test]
fn biggest() {
    // 100,000 computers, the most LeetCode allows. All but the last are connected to the first
    // There are no spare cables
    let connections: Vec<Vec<i32>> = (0..99998).map(|i| vec![0, i + 1]).collect();
    assert_eq!(Solution::make_connected(100000, connections), -1);
}

#[test]
fn biggest_connected() {
    let connections: Vec<Vec<i32>> = (0..99999).map(|i| vec![0, i + 1]).collect();
    assert_eq!(Solution::make_connected(100000, connections), 0);
}
