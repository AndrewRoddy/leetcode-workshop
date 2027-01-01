use crate::Solution;

#[test]
fn examples() {
    assert_eq!(Solution::next_greater_elements(vec![1, 2, 1]), vec![2, -1, 2]);
    assert_eq!(Solution::next_greater_elements(vec![1, 2, 3, 4, 3]), vec![2, 3, 4, -1, 4]);
}

#[test]
fn edges() {
    assert_eq!(Solution::next_greater_elements(vec![5]), vec![-1]);
    assert_eq!(Solution::next_greater_elements(vec![3, 3, 3]), vec![-1, -1, -1]);
    assert_eq!(Solution::next_greater_elements(vec![5, 4, 3, 2, 1]), vec![-1, 5, 5, 5, 5]);
    assert_eq!(Solution::next_greater_elements(vec![-2, -1]), vec![-1, -1]); // The first answer really is the number -1
}

#[test]
fn more_edges() {
    assert_eq!(Solution::next_greater_elements(vec![1, 2, 3, 2, 1]), vec![2, 3, -1, 3, 2]);
    assert_eq!(Solution::next_greater_elements(vec![3, 8, 4, 1, 2]), vec![8, -1, 8, 2, 3]); // The 2 wraps around to the 3
    assert_eq!(Solution::next_greater_elements(vec![1000000000, -1000000000]), vec![-1, 1000000000]);
}

#[test]
fn biggest() {
    // 10,000 numbers, the most LeetCode allows. All but the first wrap around
    let nums: Vec<i32> = (0..10000).map(|i| 10000 - i).collect();
    let expected: Vec<i32> = (0..10000).map(|i| if i == 0 { -1 } else { 10000 }).collect();
    // assert_eq would print both in full
    assert!(Solution::next_greater_elements(nums) == expected);
}
