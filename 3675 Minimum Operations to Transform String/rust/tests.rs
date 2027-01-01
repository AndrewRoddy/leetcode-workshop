use crate::Solution;

#[test]
fn examples() {
    assert_eq!(Solution::min_operations("yz".to_string()), 2);
    assert_eq!(Solution::min_operations("a".to_string()), 0);
}

#[test]
fn edges() {
    assert_eq!(Solution::min_operations("aaaaaaaaaa".to_string()), 0);
    assert_eq!(Solution::min_operations("z".to_string()), 1);
    assert_eq!(Solution::min_operations("b".to_string()), 25);
    assert_eq!(Solution::min_operations("zab".to_string()), 25); // Smallest letter isn't first
    assert_eq!(Solution::min_operations("abcz".to_string()), 25);
}

#[test]
fn more_edges() {
    assert_eq!(Solution::min_operations("az".to_string()), 1);
    assert_eq!(Solution::min_operations("mz".to_string()), 14);
    assert_eq!(Solution::min_operations("zzzzb".to_string()), 25); // Smallest letter at the end
}

#[test]
fn biggest() {
    // 500,000 letters, the most LeetCode allows. Only the last one isn't an a
    let s = ["a".repeat(499999), "b".to_string()].concat();
    assert_eq!(Solution::min_operations(s), 25);
}
