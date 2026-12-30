use crate::Solution;

#[test]
fn examples() {
    assert_eq!(Solution::find_circle_num(vec![vec![1, 1, 0], vec![1, 1, 0], vec![0, 0, 1]]), 2);
    assert_eq!(Solution::find_circle_num(vec![vec![1, 0, 0], vec![0, 1, 0], vec![0, 0, 1]]), 3);
}

#[test]
fn edges() {
    assert_eq!(Solution::find_circle_num(vec![vec![1]]), 1);
    assert_eq!(Solution::find_circle_num(vec![vec![1, 0, 0, 1], vec![0, 1, 1, 0], vec![0, 1, 1, 1], vec![1, 0, 1, 1]]), 1); // 0 reaches 1 through 3 and 2
    assert_eq!(Solution::find_circle_num(vec![vec![1, 1], vec![1, 1]]), 1);
}
