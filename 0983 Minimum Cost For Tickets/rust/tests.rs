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

#[test]
fn more_edges() {
    assert_eq!(Solution::mincost_tickets(vec![1, 7], vec![5, 5, 99]), 5); // 7 days covers the 1st to the 7th
    assert_eq!(Solution::mincost_tickets(vec![1, 8], vec![5, 5, 99]), 10); // But not the 8th
    assert_eq!(Solution::mincost_tickets(vec![1, 30], vec![9, 9, 9]), 9);
    assert_eq!(Solution::mincost_tickets(vec![1, 31], vec![9, 9, 9]), 18);
    assert_eq!(Solution::mincost_tickets(vec![1, 2, 3], vec![5, 20, 4]), 4); // The 30-day pass is the cheapest
}

#[test]
fn biggest() {
    // Every day of the year. Twelve 30-day passes and one 7-day pass
    // Too slow without saving earlier answers
    let days: Vec<i32> = (0..365).map(|i| i + 1).collect();
    assert_eq!(Solution::mincost_tickets(days, vec![2, 7, 15]), 187);
}
