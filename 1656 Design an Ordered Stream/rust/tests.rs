use crate::OrderedStream;

#[test]
fn examples() {
    let mut stream = OrderedStream::new(5);
    assert_eq!(stream.insert(3, "ccccc".to_string()), Vec::<&str>::new());
    assert_eq!(stream.insert(1, "aaaaa".to_string()), vec!["aaaaa"]);
    assert_eq!(stream.insert(2, "bbbbb".to_string()), vec!["bbbbb", "ccccc"]);
    assert_eq!(stream.insert(5, "eeeee".to_string()), Vec::<&str>::new());
    assert_eq!(stream.insert(4, "ddddd".to_string()), vec!["ddddd", "eeeee"]);
}

#[test]
fn one_value() {
    let mut stream = OrderedStream::new(1);
    assert_eq!(stream.insert(1, "hello".to_string()), vec!["hello"]);
}

#[test]
fn backwards() {
    let mut stream = OrderedStream::new(3);
    assert_eq!(stream.insert(3, "ccccc".to_string()), Vec::<&str>::new());
    assert_eq!(stream.insert(2, "bbbbb".to_string()), Vec::<&str>::new());
    assert_eq!(stream.insert(1, "aaaaa".to_string()), vec!["aaaaa", "bbbbb", "ccccc"]);
}

/// A different five letter word for every id
fn word(id: i32) -> String {
    format!("{id:05}").bytes().map(|digit| (digit - b'0' + b'a') as char).collect()
}

#[test]
fn biggest_backwards() {
    // 1000 values, the most LeetCode allows. Nothing comes out until the last one
    let mut stream = OrderedStream::new(1000);
    for id in (2..=1000).rev() {
        assert_eq!(stream.insert(id, word(id)), Vec::<String>::new());
    }
    assert_eq!(stream.insert(1, word(1)), (1..=1000).map(word).collect::<Vec<_>>());
}

#[test]
fn biggest_in_order() {
    // Each value comes straight out
    let mut stream = OrderedStream::new(1000);
    for id in 1..=1000 {
        assert_eq!(stream.insert(id, word(id)), vec![word(id)]);
    }
}
