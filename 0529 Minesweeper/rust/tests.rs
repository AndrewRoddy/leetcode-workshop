use crate::Solution;

#[test]
fn examples() {
    assert_eq!(Solution::update_board(vec![vec!['E', 'E', 'E', 'E', 'E'], vec!['E', 'E', 'M', 'E', 'E'], vec!['E', 'E', 'E', 'E', 'E'], vec!['E', 'E', 'E', 'E', 'E']], vec![3, 0]), vec![vec!['B', '1', 'E', '1', 'B'], vec!['B', '1', 'M', '1', 'B'], vec!['B', '1', '1', '1', 'B'], vec!['B', 'B', 'B', 'B', 'B']]);
    assert_eq!(Solution::update_board(vec![vec!['B', '1', 'E', '1', 'B'], vec!['B', '1', 'M', '1', 'B'], vec!['B', '1', '1', '1', 'B'], vec!['B', 'B', 'B', 'B', 'B']], vec![1, 2]), vec![vec!['B', '1', 'E', '1', 'B'], vec!['B', '1', 'X', '1', 'B'], vec!['B', '1', '1', '1', 'B'], vec!['B', 'B', 'B', 'B', 'B']]);
}

#[test]
fn edges() {
    assert_eq!(Solution::update_board(vec![vec!['E']], vec![0, 0]), vec![vec!['B']]);
    assert_eq!(Solution::update_board(vec![vec!['M']], vec![0, 0]), vec![vec!['X']]);
    assert_eq!(Solution::update_board(vec![vec!['M', 'E'], vec!['E', 'M']], vec![0, 1]), vec![vec!['M', '2'], vec!['E', 'M']]); // Next to a mine, so nothing else is revealed
    assert_eq!(Solution::update_board(vec![vec!['M', 'M', 'M'], vec!['M', 'E', 'M'], vec!['M', 'M', 'M']], vec![1, 1]), vec![vec!['M', 'M', 'M'], vec!['M', '8', 'M'], vec!['M', 'M', 'M']]);
}
