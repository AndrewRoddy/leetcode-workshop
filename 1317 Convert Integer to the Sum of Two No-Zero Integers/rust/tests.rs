use crate::Solution;

#[test]
fn every_n() {
    // Any answer works as long as both are positive, have no zeros, and sum to n
    // 2 to 10000 is every input LeetCode allows
    for n in 2..=10000 {
        let out = Solution::get_no_zero_integers(n);
        assert_eq!(out.len(), 2, "wrong length for n = {n}");
        assert!(out[0] > 0 && out[1] > 0, "not positive for n = {n}: {out:?}");
        assert!(!format!("{}{}", out[0], out[1]).contains('0'), "has a zero for n = {n}: {out:?}");
        assert_eq!(out[0] + out[1], n, "wrong sum for n = {n}: {out:?}");
    }
}
