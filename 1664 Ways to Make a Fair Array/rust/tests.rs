use crate::Solution;

#[test]
fn examples() {
    assert_eq!(Solution::ways_to_make_fair(vec![2, 1, 6, 4]), 1);
    assert_eq!(Solution::ways_to_make_fair(vec![1, 1, 1]), 3);
    assert_eq!(Solution::ways_to_make_fair(vec![1, 2, 3]), 0);
}

#[test]
fn edges() {
    assert_eq!(Solution::ways_to_make_fair(vec![5]), 1); // An empty array is fair
    assert_eq!(Solution::ways_to_make_fair(vec![3, 4]), 0);
    assert_eq!(Solution::ways_to_make_fair(vec![4, 1, 1, 2, 5, 1, 5, 4]), 2);
}
