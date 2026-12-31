struct BrowserHistory {
    // fields here
}

impl BrowserHistory {
    fn new(homepage: String) -> Self {
        // code here
        Self {}
    }

    fn visit(&mut self, url: String) {
        // code here
    }

    fn back(&mut self, steps: i32) -> String {
        // code here
        String::new()
    }

    fn forward(&mut self, steps: i32) -> String {
        // code here
        String::new()
    }
}

fn main() {
    let mut history = BrowserHistory::new("leetcode.com".to_string());
    history.visit("google.com".to_string());
    history.visit("facebook.com".to_string());
    history.visit("youtube.com".to_string());
    println!("{}", history.back(1));
    println!("{}", history.back(1));
    println!("{}", history.forward(1));
    history.visit("linkedin.com".to_string());
    println!("{}", history.forward(2));
    println!("{}", history.back(2));
    println!("{}", history.back(7));
}

#[cfg(test)]
mod tests;
