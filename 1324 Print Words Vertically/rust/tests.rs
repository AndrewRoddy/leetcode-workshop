use crate::Solution;

#[test]
fn examples() {
    assert_eq!(Solution::print_vertically("HOW ARE YOU".to_string()), vec!["HAY", "ORO", "WEU"]);
    assert_eq!(Solution::print_vertically("TO BE OR NOT TO BE".to_string()), vec!["TBONTB", "OEROOE", "   T"]);
    assert_eq!(Solution::print_vertically("CONTEST IS COMING".to_string()), vec!["CIC", "OSO", "N M", "T I", "E N", "S G", "T"]);
}

#[test]
fn edges() {
    assert_eq!(Solution::print_vertically("A".to_string()), vec!["A"]);
    assert_eq!(Solution::print_vertically("HELLO".to_string()), vec!["H", "E", "L", "L", "O"]);
    assert_eq!(Solution::print_vertically("A BC DEF".to_string()), vec!["ABD", " CE", "  F"]);
}

#[test]
fn more_edges() {
    assert_eq!(Solution::print_vertically("AB C DEF".to_string()), vec!["ACD", "B E", "  F"]);
    assert_eq!(Solution::print_vertically("ABC D".to_string()), vec!["AD", "B", "C"]); // No spaces at the end
    assert_eq!(Solution::print_vertically("A B C".to_string()), vec!["ABC"]);
}
