use crate::Solution;
use std::collections::HashSet;

#[test]
fn every_n() {
    // Any answer works as long as it is n unique integers that sum to zero
    // 1 to 1000 is every input LeetCode allows
    for n in 1..=1000 {
        let out = Solution::sum_zero(n);
        let unique: HashSet<_> = out.iter().collect();
        assert_eq!(out.len(), n as usize, "wrong length for n = {n}");
        assert_eq!(unique.len(), n as usize, "repeated number for n = {n}");
        assert_eq!(out.iter().sum::<i32>(), 0, "wrong sum for n = {n}");
    }
}
