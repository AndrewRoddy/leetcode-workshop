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
