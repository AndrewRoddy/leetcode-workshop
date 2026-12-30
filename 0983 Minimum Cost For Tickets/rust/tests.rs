use crate::Solution;

#[test]
fn examples() {
    assert_eq!(Solution::mincost_tickets(vec![1, 4, 6, 7, 8, 20], vec![2, 7, 15]), 11);
    assert_eq!(Solution::mincost_tickets(vec![1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 30, 31], vec![2, 7, 15]), 17);
}

#[test]
fn edges() {
    assert_eq!(Solution::mincost_tickets(vec![5], vec![2, 7, 15]), 2);
    assert_eq!(Solution::mincost_tickets(vec![5], vec![9, 3, 7]), 3); // The 7-day pass is cheaper than the 1-day
    assert_eq!(Solution::mincost_tickets(vec![1, 365], vec![2, 7, 15]), 4);
}
