use crate::Solution;

#[test]
fn examples() {
    assert_eq!(Solution::partition_labels("ababcbacadefegdehijhklij".to_string()), vec![9, 7, 8]);
    assert_eq!(Solution::partition_labels("eccbbbbdec".to_string()), vec![10]);
}

#[test]
fn edges() {
    assert_eq!(Solution::partition_labels("a".to_string()), vec![1]);
    assert_eq!(Solution::partition_labels("abc".to_string()), vec![1, 1, 1]);
    assert_eq!(Solution::partition_labels("aaa".to_string()), vec![3]);
    assert_eq!(Solution::partition_labels("caedbdedda".to_string()), vec![1, 9]);
}

#[test]
fn more_edges() {
    assert_eq!(Solution::partition_labels("abcab".to_string()), vec![5]); // The c is inside
    assert_eq!(Solution::partition_labels("aabbcc".to_string()), vec![2, 2, 2]);
    assert_eq!(Solution::partition_labels("abacdc".to_string()), vec![3, 3]);
    assert_eq!(Solution::partition_labels("qiejxqfnqceocmy".to_string()), vec![13, 1, 1]);
}

#[test]
fn biggest() {
    // 500 letters, the most LeetCode allows
    let s = ["a".repeat(250), "b".repeat(250)].concat();
    assert_eq!(Solution::partition_labels(s), vec![250, 250]);
}

#[test]
fn biggest_one_part() {
    let s = "ab".repeat(250);
    assert_eq!(Solution::partition_labels(s), vec![500]);
}
