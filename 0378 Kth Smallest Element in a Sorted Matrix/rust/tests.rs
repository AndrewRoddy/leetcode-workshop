use crate::Solution;

#[test]
fn examples() {
    assert_eq!(Solution::kth_smallest(vec![vec![1, 5, 9], vec![10, 11, 13], vec![12, 13, 15]], 8), 13);
    assert_eq!(Solution::kth_smallest(vec![vec![-5]], 1), -5);
}

#[test]
fn edges() {
    assert_eq!(Solution::kth_smallest(vec![vec![1, 2], vec![1, 3]], 2), 1); // A repeat
    assert_eq!(Solution::kth_smallest(vec![vec![1, 2], vec![1, 3]], 4), 3); // The largest
    assert_eq!(Solution::kth_smallest(vec![vec![-9, -4, 0], vec![-7, 2, 5], vec![1, 3, 8]], 5), 1);
}
