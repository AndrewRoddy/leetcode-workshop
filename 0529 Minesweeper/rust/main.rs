struct Solution;

impl Solution {
    pub fn update_board(board: Vec<Vec<char>>, click: Vec<i32>) -> Vec<Vec<char>> {
        // code here
        vec![]
    }
}

fn main() {
    println!("{:?}", Solution::update_board(vec![vec!['E', 'E', 'E', 'E', 'E'], vec!['E', 'E', 'M', 'E', 'E'], vec!['E', 'E', 'E', 'E', 'E'], vec!['E', 'E', 'E', 'E', 'E']], vec![3, 0]));
}

#[cfg(test)]
mod tests;
