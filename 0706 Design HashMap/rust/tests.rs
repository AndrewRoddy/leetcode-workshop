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

#[test]
fn biggest() {
    // 3000 keys, spread over the whole range. Then half of them are removed
    let mut map = MyHashMap::new();
    for i in 0..3000 {
        map.put(i * 331, i);
    }
    for i in (0..3000).step_by(2) {
        map.remove(i * 331);
    }
    for i in 0..3000 {
        assert_eq!(map.get(i * 331), if i % 2 == 0 { -1 } else { i });
    }
}

#[test]
fn put_back() {
    let mut map = MyHashMap::new();
    map.put(3, 4);
    map.remove(3);
    map.put(3, 5);
    assert_eq!(map.get(3), 5);
    map.put(3, 0);
    assert_eq!(map.get(3), 0); // A 0 isn't the same as missing
}
