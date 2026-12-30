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
