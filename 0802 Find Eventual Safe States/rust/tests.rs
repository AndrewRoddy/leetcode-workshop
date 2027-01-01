use crate::Solution;

#[test]
fn examples() {
    assert_eq!(Solution::eventual_safe_nodes(vec![vec![1, 2], vec![2, 3], vec![5], vec![0], vec![5], vec![], vec![]]), vec![2, 4, 5, 6]);
    assert_eq!(Solution::eventual_safe_nodes(vec![vec![1, 2, 3, 4], vec![1, 2], vec![3, 4], vec![0, 4], vec![]]), vec![4]);
}

#[test]
fn edges() {
    assert_eq!(Solution::eventual_safe_nodes(vec![vec![]]), vec![0]);
    assert_eq!(Solution::eventual_safe_nodes(vec![vec![0]]), Vec::<i32>::new()); // Leads to itself
    assert_eq!(Solution::eventual_safe_nodes(vec![vec![1], vec![2], vec![]]), vec![0, 1, 2]);
    assert_eq!(Solution::eventual_safe_nodes(vec![vec![1], vec![0], vec![0]]), Vec::<i32>::new()); // 2 leads into a loop
}

#[test]
fn more_edges() {
    assert_eq!(Solution::eventual_safe_nodes(vec![vec![1], vec![1], vec![]]), vec![2]);
    assert_eq!(Solution::eventual_safe_nodes(vec![vec![], vec![0, 2, 3, 4], vec![3], vec![4], vec![]]), vec![0, 1, 2, 3, 4]);
    assert_eq!(Solution::eventual_safe_nodes(vec![vec![1, 2], vec![], vec![0]]), vec![1]); // One safe way out isn't enough
}

#[test]
fn biggest() {
    // 10,000 nodes, the most LeetCode allows. They form loops of 100
    let graph: Vec<Vec<i32>> = (0..10000).map(|i| vec![if i % 100 == 99 { i - 99 } else { i + 1 }]).collect();
    assert_eq!(Solution::eventual_safe_nodes(graph), Vec::<i32>::new());
}

#[test]
fn self_loop() {
    // Only the last node leads to itself, and everyone else leads to it
    let graph: Vec<Vec<i32>> = (0..1000).map(|i| vec![if i < 999 { i + 1 } else { 999 }]).collect();
    assert_eq!(Solution::eventual_safe_nodes(graph), Vec::<i32>::new());
}
