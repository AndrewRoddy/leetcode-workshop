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

#[test]
fn more_edges() {
    assert_eq!(sorted(Solution::find_duplicate(strings(&["a x.txt(1)", "b x.txt(2)"]))), sorted(Vec::<Vec<&str>>::new())); // The same name, but different contents
    assert_eq!(sorted(Solution::find_duplicate(strings(&["a x.txt(1)", "b y.txt(1)", "c z.txt(1)"]))), sorted(vec![vec!["a/x.txt", "b/y.txt", "c/z.txt"]])); // Three matches
    assert_eq!(sorted(Solution::find_duplicate(strings(&["a x.txt(1) y.txt(2)", "b z.txt(2) w.txt(3)"]))), sorted(vec![vec!["a/y.txt", "b/z.txt"]])); // Only one of them has a match
}

#[test]
fn biggest() {
    // 20,000 folders, the most LeetCode allows. Every file has one match
    let paths: Vec<String> = (0..20000).map(|i| format!("d{} f.txt(c{})", i, i % 10000)).collect();
    let expected: Vec<Vec<String>> = (0..10000).map(|i| vec![format!("d{i}/f.txt"), format!("d{}/f.txt", i + 10000)]).collect();
    // assert_eq would print both in full
    assert!(sorted(Solution::find_duplicate(paths)) == sorted(expected));
}
