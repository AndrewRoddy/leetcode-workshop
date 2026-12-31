struct Solution;

impl Solution {
    pub fn find_redundant_connection(edges: Vec<Vec<i32>>) -> Vec<i32> {
        // code here
        vec![]
    }
}

fn main() {
    println!("{:?}", Solution::find_redundant_connection(vec![vec![1, 2], vec![1, 3], vec![2, 3]]));
}

#[cfg(test)]
mod tests;
