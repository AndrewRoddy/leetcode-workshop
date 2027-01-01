use crate::Solution;

#[test]
fn examples() {
    assert_eq!(Solution::merge_triplets(vec![vec![2, 5, 3], vec![1, 8, 4], vec![1, 7, 5]], vec![2, 7, 5]), true);
    assert_eq!(Solution::merge_triplets(vec![vec![3, 4, 5], vec![4, 5, 6]], vec![3, 2, 5]), false);
    assert_eq!(Solution::merge_triplets(vec![vec![2, 5, 3], vec![2, 3, 4], vec![1, 2, 5], vec![5, 2, 3]], vec![5, 5, 5]), true);
}

#[test]
fn edges() {
    assert_eq!(Solution::merge_triplets(vec![vec![1, 2, 3]], vec![1, 2, 3]), true); // Already there
    assert_eq!(Solution::merge_triplets(vec![vec![1, 2, 3]], vec![3, 2, 1]), false);
    assert_eq!(Solution::merge_triplets(vec![vec![5, 1, 9], vec![1, 5, 1], vec![1, 1, 5]], vec![5, 5, 5]), false); // The only 5 in front comes with a 9
}

#[test]
fn more_edges() {
    assert_eq!(Solution::merge_triplets(vec![vec![1, 1, 1], vec![5, 1, 1], vec![1, 5, 1]], vec![5, 5, 1]), true);
    assert_eq!(Solution::merge_triplets(vec![vec![3, 5, 1], vec![10, 5, 7]], vec![3, 5, 7]), false); // The only 7 comes with a 10
    assert_eq!(Solution::merge_triplets(vec![vec![2, 2, 2]], vec![1, 1, 1]), false);
}

#[test]
fn biggest() {
    // 100,000 triplets, the most LeetCode allows
    let triplets: Vec<Vec<i32>> = (0..100000).map(|i| vec![1, 1, i % 999 + 1]).collect();
    assert_eq!(Solution::merge_triplets(triplets, vec![1, 1, 999]), true);
}

#[test]
fn biggest_no_match() {
    let triplets: Vec<Vec<i32>> = (0..100000).map(|i| vec![1, 1, i % 999 + 1]).collect();
    assert_eq!(Solution::merge_triplets(triplets, vec![2, 1, 999]), false);
}
