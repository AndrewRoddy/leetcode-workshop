use crate::Solution;
use crate::tree::make_tree;

/// Decimals can be off by a tiny amount
fn is_close(a: Vec<f64>, b: Vec<f64>) -> bool {
    a.len() == b.len() && a.iter().zip(&b).all(|(x, y)| (x - y).abs() < 1e-5)
}

#[test]
fn examples() {
    assert!(is_close(Solution::average_of_levels(make_tree("[3,9,20,null,null,15,7]")), vec![3.0, 14.5, 11.0]));
    assert!(is_close(Solution::average_of_levels(make_tree("[3,9,20,15,7]")), vec![3.0, 14.5, 11.0]));
}

#[test]
fn edges() {
    assert!(is_close(Solution::average_of_levels(make_tree("[5]")), vec![5.0]));
    assert!(is_close(Solution::average_of_levels(make_tree("[1,-1,-2]")), vec![1.0, -1.5]));
    assert!(is_close(Solution::average_of_levels(make_tree("[1,2147483647,2147483647]")), vec![1.0, 2147483647.0])); // The sum doesn't fit in 32 bits
}
