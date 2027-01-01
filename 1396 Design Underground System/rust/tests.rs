use crate::UndergroundSystem;

/// Decimals can be off by a tiny amount
fn is_close(a: f64, b: f64) -> bool {
    (a - b).abs() < 1e-5
}

#[test]
fn examples() {
    let mut system = UndergroundSystem::new();
    system.check_in(45, "Leyton".to_string(), 3);
    system.check_in(32, "Paradise".to_string(), 8);
    system.check_out(45, "Waterloo".to_string(), 15);
    system.check_out(32, "Cambridge".to_string(), 22);
    assert!(is_close(system.get_average_time("Paradise".to_string(), "Cambridge".to_string()), 14.0));
    system.check_in(10, "Leyton".to_string(), 24);
    system.check_out(10, "Waterloo".to_string(), 38);
    assert!(is_close(system.get_average_time("Leyton".to_string(), "Waterloo".to_string()), 13.0));
}

#[test]
fn decimals() {
    let mut system = UndergroundSystem::new();
    system.check_in(1, "A".to_string(), 1);
    system.check_out(1, "B".to_string(), 4);
    system.check_in(1, "A".to_string(), 5);
    system.check_out(1, "B".to_string(), 9);
    assert!(is_close(system.get_average_time("A".to_string(), "B".to_string()), 3.5));
    system.check_in(2, "A".to_string(), 10);
    system.check_out(2, "B".to_string(), 13);
    assert!(is_close(system.get_average_time("A".to_string(), "B".to_string()), 3.3333333333333335));
}

#[test]
fn both_directions() {
    let mut system = UndergroundSystem::new();
    system.check_in(1, "A".to_string(), 1);
    system.check_out(1, "B".to_string(), 11);
    system.check_in(1, "B".to_string(), 20);
    system.check_out(1, "A".to_string(), 40);
    assert!(is_close(system.get_average_time("A".to_string(), "B".to_string()), 10.0));
    assert!(is_close(system.get_average_time("B".to_string(), "A".to_string()), 20.0));
}

#[test]
fn similar_names() {
    // Both pairs look the same when joined together
    let mut system = UndergroundSystem::new();
    system.check_in(1, "ab".to_string(), 1);
    system.check_in(2, "a".to_string(), 1);
    system.check_out(1, "c".to_string(), 11);
    system.check_out(2, "bc".to_string(), 21);
    assert!(is_close(system.get_average_time("ab".to_string(), "c".to_string()), 10.0));
    assert!(is_close(system.get_average_time("a".to_string(), "bc".to_string()), 20.0));
}

#[test]
fn many_people() {
    // 5000 people who are all inside at the same time. Trips take 10001 to 15000
    let mut system = UndergroundSystem::new();
    for i in 1..=5000 {
        system.check_in(i, "A".to_string(), i);
    }
    for i in 1..=5000 {
        system.check_out(i, "B".to_string(), 10000 + 2 * i);
    }
    assert!(is_close(system.get_average_time("A".to_string(), "B".to_string()), 12500.5));
}
