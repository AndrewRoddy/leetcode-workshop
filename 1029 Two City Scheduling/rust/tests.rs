use crate::Solution;

#[test]
fn examples() {
    assert_eq!(Solution::two_city_sched_cost(vec![vec![10, 20], vec![30, 200], vec![400, 50], vec![30, 20]]), 110);
    assert_eq!(Solution::two_city_sched_cost(vec![vec![259, 770], vec![448, 54], vec![926, 667], vec![184, 139], vec![840, 118], vec![577, 469]]), 1859);
}

#[test]
fn edges() {
    assert_eq!(Solution::two_city_sched_cost(vec![vec![1, 100], vec![2, 3]]), 4); // Both prefer A, but one has to go to B
    assert_eq!(Solution::two_city_sched_cost(vec![vec![5, 5], vec![5, 5]]), 10);
    assert_eq!(Solution::two_city_sched_cost(vec![vec![515, 563], vec![451, 713], vec![537, 709], vec![343, 819], vec![855, 779], vec![457, 60], vec![650, 359], vec![631, 42]]), 3086);
}
