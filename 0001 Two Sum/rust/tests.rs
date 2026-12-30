use crate::Solution;

/// The answer can be in any order, so check the indexes instead of comparing exactly
fn is_valid(nums: Vec<i32>, target: i32) -> bool {
    let out = Solution::two_sum(nums.clone(), target);
    if out.len() != 2 || out[0] == out[1] {
        return false;
    }
    match (nums.get(out[0] as usize), nums.get(out[1] as usize)) {
        (Some(a), Some(b)) => a + b == target,
        _ => false, // An index is out of range
    }
}

#[test]
fn examples() {
    assert!(is_valid(vec![2, 7, 11, 15], 9));
    assert!(is_valid(vec![3, 2, 4], 6)); // Can't use the 3 twice
    assert!(is_valid(vec![3, 3], 6));
}

#[test]
fn negatives_and_zeros() {
    assert!(is_valid(vec![-1, -2, -3, -4, -5], -8));
    assert!(is_valid(vec![0, 4, 3, 0], 0));
}
