use crate::Solution;

#[test]
fn examples() {
    assert_eq!(Solution::find_redundant_connection(vec![vec![1, 2], vec![1, 3], vec![2, 3]]), vec![2, 3]);
    assert_eq!(Solution::find_redundant_connection(vec![vec![1, 2], vec![2, 3], vec![3, 4], vec![1, 4], vec![1, 5]]), vec![1, 4]);
}

#[test]
fn edges() {
    assert_eq!(Solution::find_redundant_connection(vec![vec![3, 4], vec![1, 2], vec![2, 4], vec![3, 5], vec![2, 5]]), vec![2, 5]);
    assert_eq!(Solution::find_redundant_connection(vec![vec![2, 3], vec![1, 2], vec![1, 3], vec![3, 4], vec![4, 5]]), vec![1, 3]); // The loop isn't at the end
}

#[test]
fn more_edges() {
    assert_eq!(Solution::find_redundant_connection(vec![vec![1, 2], vec![1, 3], vec![1, 4], vec![3, 4], vec![4, 5]]), vec![3, 4]);
    assert_eq!(Solution::find_redundant_connection(vec![vec![1, 4], vec![3, 4], vec![1, 3], vec![1, 2], vec![4, 5]]), vec![1, 3]);
    assert_eq!(Solution::find_redundant_connection(vec![vec![2, 3], vec![2, 5], vec![1, 5], vec![2, 4], vec![1, 4]]), vec![1, 4]);
}

#[test]
fn biggest() {
    // 1000 nodes in one big loop, the most LeetCode allows
    let edges: Vec<Vec<i32>> = (0..1000).map(|i| vec![if i < 999 { i + 1 } else { 1 }, if i < 999 { i + 2 } else { 1000 }]).collect();
    assert_eq!(Solution::find_redundant_connection(edges), vec![1, 1000]);
}
