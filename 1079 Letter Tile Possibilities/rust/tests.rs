use crate::Solution;

#[test]
fn examples() {
    assert_eq!(Solution::num_tile_possibilities("AAB".to_string()), 8);
    assert_eq!(Solution::num_tile_possibilities("AAABBC".to_string()), 188);
    assert_eq!(Solution::num_tile_possibilities("V".to_string()), 1);
}

#[test]
fn edges() {
    assert_eq!(Solution::num_tile_possibilities("AA".to_string()), 2);
    assert_eq!(Solution::num_tile_possibilities("AB".to_string()), 4);
    assert_eq!(Solution::num_tile_possibilities("AAAAAAA".to_string()), 7);
    assert_eq!(Solution::num_tile_possibilities("ABCDEFG".to_string()), 13699); // All different
}
