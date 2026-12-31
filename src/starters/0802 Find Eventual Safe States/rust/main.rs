struct Solution;

impl Solution {
    pub fn eventual_safe_nodes(graph: Vec<Vec<i32>>) -> Vec<i32> {
        // code here
        vec![]
    }
}

fn main() {
    println!("{:?}", Solution::eventual_safe_nodes(vec![vec![1, 2], vec![2, 3], vec![5], vec![0], vec![5], vec![], vec![]]));
}

#[cfg(test)]
mod tests;
