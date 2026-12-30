use crate::Solution;

/// The answer can be in any order, inside and out, so sort before comparing
fn sorted<T: Ord>(mut groups: Vec<Vec<T>>) -> Vec<Vec<T>> {
    for group in &mut groups {
        group.sort();
    }
    groups.sort();
    groups
}

fn strings(items: &[&str]) -> Vec<String> {
    items.iter().map(|item| item.to_string()).collect()
}

#[test]
fn examples() {
    assert_eq!(sorted(Solution::find_duplicate(strings(&["root/a 1.txt(abcd) 2.txt(efgh)", "root/c 3.txt(abcd)", "root/c/d 4.txt(efgh)", "root 4.txt(efgh)"]))), sorted(vec![vec!["root/a/2.txt", "root/c/d/4.txt", "root/4.txt"], vec!["root/a/1.txt", "root/c/3.txt"]]));
    assert_eq!(sorted(Solution::find_duplicate(strings(&["root/a 1.txt(abcd) 2.txt(efgh)", "root/c 3.txt(abcd)", "root/c/d 4.txt(efgh)"]))), sorted(vec![vec!["root/a/2.txt", "root/c/d/4.txt"], vec!["root/a/1.txt", "root/c/3.txt"]]));
}

#[test]
fn edges() {
    assert_eq!(sorted(Solution::find_duplicate(strings(&["root 1.txt(a) 2.txt(b)"]))), sorted(Vec::<Vec<&str>>::new())); // No matches
    assert_eq!(sorted(Solution::find_duplicate(strings(&["root 1.txt(same) 2.txt(same)"]))), sorted(vec![vec!["root/1.txt", "root/2.txt"]])); // Both in one folder
}
