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
