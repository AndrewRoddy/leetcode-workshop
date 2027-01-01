use crate::Solution;

#[test]
fn examples() {
    assert_eq!(Solution::reconstruct_queue(vec![vec![7, 0], vec![4, 4], vec![7, 1], vec![5, 0], vec![6, 1], vec![5, 2]]), vec![vec![5, 0], vec![7, 0], vec![5, 2], vec![6, 1], vec![4, 4], vec![7, 1]]);
    assert_eq!(Solution::reconstruct_queue(vec![vec![6, 0], vec![5, 0], vec![4, 0], vec![3, 2], vec![2, 2], vec![1, 4]]), vec![vec![4, 0], vec![5, 0], vec![2, 2], vec![3, 2], vec![1, 4], vec![6, 0]]);
}

#[test]
fn edges() {
    assert_eq!(Solution::reconstruct_queue(vec![vec![3, 0]]), vec![vec![3, 0]]);
    assert_eq!(Solution::reconstruct_queue(vec![vec![5, 1], vec![5, 2], vec![5, 0]]), vec![vec![5, 0], vec![5, 1], vec![5, 2]]); // All the same height
    assert_eq!(Solution::reconstruct_queue(vec![vec![1, 0], vec![2, 0]]), vec![vec![1, 0], vec![2, 0]]);
}

#[test]
fn more_edges() {
    assert_eq!(Solution::reconstruct_queue(vec![vec![2, 0], vec![1, 1]]), vec![vec![2, 0], vec![1, 1]]);
    assert_eq!(Solution::reconstruct_queue(vec![vec![9, 0], vec![7, 0], vec![1, 9], vec![3, 0], vec![2, 7], vec![5, 3], vec![6, 0], vec![3, 4], vec![6, 2], vec![5, 2]]), vec![vec![3, 0], vec![6, 0], vec![7, 0], vec![5, 2], vec![3, 4], vec![5, 3], vec![6, 2], vec![2, 7], vec![9, 0], vec![1, 9]]);
}

#[test]
fn biggest() {
    // 2000 people, the most LeetCode allows. Nobody has anyone taller in front
    let people: Vec<Vec<i32>> = (0..2000).map(|i| vec![2000 - i, 0]).collect();
    let expected: Vec<Vec<i32>> = (0..2000).map(|i| vec![i + 1, 0]).collect();
    // assert_eq would print both in full
    assert!(Solution::reconstruct_queue(people) == expected);
}

#[test]
fn biggest_same_height() {
    let people: Vec<Vec<i32>> = (0..2000).map(|i| vec![5, 1999 - i]).collect();
    let expected: Vec<Vec<i32>> = (0..2000).map(|i| vec![5, i]).collect();
    // assert_eq would print both in full
    assert!(Solution::reconstruct_queue(people) == expected);
}
