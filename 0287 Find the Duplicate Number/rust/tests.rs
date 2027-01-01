use crate::Solution;

#[test]
fn examples() {
    assert_eq!(Solution::find_duplicate(vec![1, 3, 4, 2, 2]), 2);
    assert_eq!(Solution::find_duplicate(vec![3, 1, 3, 4, 2]), 3);
    assert_eq!(Solution::find_duplicate(vec![3, 3, 3, 3, 3]), 3);
}

#[test]
fn edges() {
    assert_eq!(Solution::find_duplicate(vec![1, 1]), 1);
    assert_eq!(Solution::find_duplicate(vec![2, 5, 9, 6, 9, 3, 8, 9, 7, 1]), 9);
    assert_eq!(Solution::find_duplicate(vec![4, 1, 2, 4, 3]), 4); // At both ends
}

#[test]
fn more_edges() {
    assert_eq!(Solution::find_duplicate(vec![2, 2, 2, 2, 2]), 2);
    assert_eq!(Solution::find_duplicate(vec![1, 2, 3, 4, 4]), 4);
    assert_eq!(Solution::find_duplicate(vec![1, 4, 4, 2, 4]), 4); // 3 is missing
}

#[test]
fn biggest() {
    // 100,001 numbers, the most LeetCode allows. Only the last one is a repeat
    // Comparing every pair takes billions of steps
    let nums: Vec<i32> = (0..100001).map(|i| if i < 100000 { i + 1 } else { 77777 }).collect();
    assert_eq!(Solution::find_duplicate(nums), 77777);
}
