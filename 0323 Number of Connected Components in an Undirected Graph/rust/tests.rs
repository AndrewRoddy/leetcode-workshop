use crate::Solution;

#[test]
fn examples() {
    assert_eq!(Solution::count_components(5, vec![vec![0, 1], vec![1, 2], vec![3, 4]]), 2);
    assert_eq!(Solution::count_components(5, vec![vec![0, 1], vec![1, 2], vec![2, 3], vec![3, 4]]), 1);
}

#[test]
fn edges() {
    assert_eq!(Solution::count_components(4, vec![vec![2, 3]]), 3);
    assert_eq!(Solution::count_components(3, vec![vec![0, 1], vec![0, 2], vec![1, 2]]), 1); // A loop
    assert_eq!(Solution::count_components(4, vec![vec![0, 1], vec![2, 3], vec![1, 2]]), 1); // The last edge joins two groups
}

#[test]
fn more_edges() {
    assert_eq!(Solution::count_components(6, vec![vec![0, 1], vec![2, 3], vec![4, 5]]), 3);
    assert_eq!(Solution::count_components(5, vec![vec![0, 4], vec![1, 2], vec![2, 4]]), 2); // 3 is on its own
}

#[test]
fn biggest() {
    // 2000 nodes, the most LeetCode allows, in pairs
    let edges: Vec<Vec<i32>> = (0..1000).map(|i| vec![i * 2, i * 2 + 1]).collect();
    assert_eq!(Solution::count_components(2000, edges), 1000);
}

#[test]
fn long_line() {
    let edges: Vec<Vec<i32>> = (0..999).map(|i| vec![i, i + 1]).collect();
    assert_eq!(Solution::count_components(1000, edges), 1);
}
