use crate::Solution;

#[test]
fn examples() {
    assert_eq!(Solution::number_of_arithmetic_slices(vec![1, 2, 3, 4]), 3);
    assert_eq!(Solution::number_of_arithmetic_slices(vec![1]), 0);
}

#[test]
fn edges() {
    assert_eq!(Solution::number_of_arithmetic_slices(vec![1, 2]), 0);
    assert_eq!(Solution::number_of_arithmetic_slices(vec![7, 7, 7, 7]), 3); // A difference of 0
    assert_eq!(Solution::number_of_arithmetic_slices(vec![1, 2, 3, 8, 9, 10]), 2); // Two separate sections
    assert_eq!(Solution::number_of_arithmetic_slices(vec![9, 6, 3, 0, -3]), 6);
    assert_eq!(Solution::number_of_arithmetic_slices(vec![1, 2, 4, 8]), 0);
}
