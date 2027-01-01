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

#[test]
fn more_edges() {
    assert_eq!(Solution::ways_to_make_fair(vec![1, 1]), 0);
    assert_eq!(Solution::ways_to_make_fair(vec![2, 2, 2, 2, 2]), 5);
    assert_eq!(Solution::ways_to_make_fair(vec![1, 2, 1, 2, 1]), 1);
    assert_eq!(Solution::ways_to_make_fair(vec![6, 1, 7, 4, 1]), 0);
}

#[test]
fn biggest() {
    // Almost 100,000 numbers, the most LeetCode allows. Any one of them can go
    // Adding everything up again for each one takes billions of steps
    let nums: Vec<i32> = (0..99999).map(|i| 5).collect();
    assert_eq!(Solution::ways_to_make_fair(nums), 99999);
}
