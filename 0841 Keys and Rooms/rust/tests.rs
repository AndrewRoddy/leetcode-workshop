use crate::Solution;

#[test]
fn examples() {
    assert_eq!(Solution::can_visit_all_rooms(vec![vec![1], vec![2], vec![3], vec![]]), true);
    assert_eq!(Solution::can_visit_all_rooms(vec![vec![1, 3], vec![3, 0, 1], vec![2], vec![0]]), false);
}

#[test]
fn edges() {
    assert_eq!(Solution::can_visit_all_rooms(vec![vec![], vec![]]), false);
    assert_eq!(Solution::can_visit_all_rooms(vec![vec![1], vec![0]]), true);
    assert_eq!(Solution::can_visit_all_rooms(vec![vec![3], vec![], vec![1], vec![2]]), true);
    assert_eq!(Solution::can_visit_all_rooms(vec![vec![1], vec![0], vec![3], vec![2]]), false); // 2 and 3 only open each other
}
