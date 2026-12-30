struct Solution;

impl Solution {
    pub fn closed_island(grid: Vec<Vec<i32>>) -> i32 {
        // code here
        0
    }
}

fn main() {
    println!("{}", Solution::closed_island(vec![vec![0, 0, 1, 0, 0], vec![0, 1, 0, 1, 0], vec![0, 1, 1, 1, 0]]));
}

#[cfg(test)]
mod tests;
