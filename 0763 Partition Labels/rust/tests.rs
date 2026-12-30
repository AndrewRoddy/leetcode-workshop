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
