use crate::Solution;

#[test]
fn examples() {
    assert_eq!(Solution::find_judge(2, vec![vec![1, 2]]), 2);
    assert_eq!(Solution::find_judge(3, vec![vec![1, 3], vec![2, 3]]), 3);
    assert_eq!(Solution::find_judge(3, vec![vec![1, 3], vec![2, 3], vec![3, 1]]), -1);
}

#[test]
fn edges() {
    assert_eq!(Solution::find_judge(1, vec![]), 1); // Nobody else has to trust them
    assert_eq!(Solution::find_judge(2, vec![]), -1);
    assert_eq!(Solution::find_judge(3, vec![vec![1, 2], vec![2, 3]]), -1);
    assert_eq!(Solution::find_judge(4, vec![vec![1, 3], vec![1, 4], vec![2, 3], vec![2, 4], vec![4, 3]]), 3);
}

#[test]
fn more_edges() {
    assert_eq!(Solution::find_judge(4, vec![vec![1, 2], vec![3, 2]]), -1); // 4 doesn't trust anyone, but 4 isn't trusted either
    assert_eq!(Solution::find_judge(3, vec![vec![1, 2], vec![3, 2], vec![2, 1]]), -1); // Everyone trusts 2, but 2 trusts 1
}

#[test]
fn biggest() {
    // 1000 people, the most LeetCode allows. Everyone trusts the last one
    let trust: Vec<Vec<i32>> = (0..999).map(|i| vec![i + 1, 1000]).collect();
    assert_eq!(Solution::find_judge(1000, trust), 1000);
}
