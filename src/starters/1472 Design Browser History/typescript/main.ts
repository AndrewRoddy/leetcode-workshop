export class BrowserHistory {
    constructor(homepage: string) {
        // code here
    }

    visit(url: string): void {
        // code here
    }

    back(steps: number): string {
        // code here
        return "";
    }

    forward(steps: number): string {
        // code here
        return "";
    }
}

// Skipped when tests.ts imports this file
if (process.argv[1] === import.meta.filename) {
    const history = new BrowserHistory("leetcode.com");
    history.visit("google.com");
    history.visit("facebook.com");
    history.visit("youtube.com");
    console.log(history.back(1));
    console.log(history.back(1));
    console.log(history.forward(1));
    history.visit("linkedin.com");
    console.log(history.forward(2));
    console.log(history.back(2));
    console.log(history.back(7));
}
