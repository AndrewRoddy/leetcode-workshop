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

#[test]
fn big() {
    // A full tree with 13 levels and 8191 nodes, close to LeetCode's limit of 10000
    // Each level goes from its first number to one less than double that, like 4 to 7
    let counting: Vec<String> = (1..=8191).map(|i| i.to_string()).collect();
    let averages = (0..13).map(|level| 2f64.powi(level)).map(|first| (first + first * 2.0 - 1.0) / 2.0).collect();
    assert!(is_close(Solution::average_of_levels(make_tree(&counting.join(","))), averages));

    // The biggest and smallest values allowed, which need more than 32 bits to add up
    let biggest = ["2147483647"; 8191].join(",");
    let smallest = ["-2147483648"; 8191].join(",");
    assert!(is_close(Solution::average_of_levels(make_tree(&biggest)), vec![2147483647.0; 13]));
    assert!(is_close(Solution::average_of_levels(make_tree(&smallest)), vec![-2147483648.0; 13]));
}
