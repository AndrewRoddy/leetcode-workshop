struct Solution;

impl Solution {
    pub fn move_zeroes(nums: &mut Vec<i32>) {
        // code here
    }
}

fn main() {
    let mut nums = vec![0, 1, 0, 3, 12];
    Solution::move_zeroes(&mut nums);
    println!("{:?}", nums);
}

#[cfg(test)]
mod tests;
