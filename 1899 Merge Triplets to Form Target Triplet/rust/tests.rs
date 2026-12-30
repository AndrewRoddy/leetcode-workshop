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
