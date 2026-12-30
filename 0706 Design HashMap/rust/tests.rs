use crate::MyHashMap;

#[test]
fn examples() {
    let mut map = MyHashMap::new();
    map.put(1, 1);
    map.put(2, 2);
    assert_eq!(map.get(1), 1);
    assert_eq!(map.get(3), -1);
    map.put(2, 1);
    assert_eq!(map.get(2), 1);
    map.remove(2);
    assert_eq!(map.get(2), -1);
}

#[test]
fn edges() {
    let mut map = MyHashMap::new();
    map.remove(5); // Removing a missing key does nothing
    map.put(0, 0);
    assert_eq!(map.get(0), 0);
    map.put(1000000, 7);
    assert_eq!(map.get(1000000), 7);
    assert_eq!(map.get(0), 0);
}

#[test]
fn possible_collisions() {
    let mut map = MyHashMap::new();
    map.put(1, 10);
    map.put(1001, 20);
    map.put(10001, 30);
    map.remove(1001);
    assert_eq!(map.get(1), 10);
    assert_eq!(map.get(1001), -1);
    assert_eq!(map.get(10001), 30);
}
