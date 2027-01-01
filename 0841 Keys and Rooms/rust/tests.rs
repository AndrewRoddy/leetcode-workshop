use crate::Solution;

#[test]
fn examples() {
    assert_eq!(Solution::can_visit_all_rooms(vec![vec![1], vec![2], vec![3], vec![]]), true);
    assert_eq!(Solution::can_visit_all_rooms(vec![vec![1, 3], vec![3, 0, 1], vec![2], vec![0]]), false);
}

#[test]
fn edges() {
    assert_eq!(Solution::can_visit_all_rooms(vec![vec![], vec![]]), false);
    assert_eq!(Solution::can_visit_all_rooms(vec![vec![1], vec![0]]), true);
    assert_eq!(Solution::can_visit_all_rooms(vec![vec![3], vec![], vec![1], vec![2]]), true);
    assert_eq!(Solution::can_visit_all_rooms(vec![vec![1], vec![0], vec![3], vec![2]]), false); // 2 and 3 only open each other
}

#[test]
fn more_edges() {
    assert_eq!(Solution::can_visit_all_rooms(vec![vec![2], vec![], vec![1]]), true);
    assert_eq!(Solution::can_visit_all_rooms(vec![vec![1, 2], vec![], vec![]]), true);
    assert_eq!(Solution::can_visit_all_rooms(vec![vec![1], vec![], vec![1]]), false); // Nobody has the key to 2
}

#[test]
fn biggest() {
    // 1000 rooms, the most LeetCode allows. Each has the key to the next one
    let rooms: Vec<Vec<i32>> = (0..1000).map(|i| vec![(i + 1) % 1000]).collect();
    assert_eq!(Solution::can_visit_all_rooms(rooms), true);
}

#[test]
fn last_room_locked() {
    // The keys loop back before reaching the last room
    let rooms: Vec<Vec<i32>> = (0..1000).map(|i| vec![(i + 1) % 999]).collect();
    assert_eq!(Solution::can_visit_all_rooms(rooms), false);
}
