export class Trie {
    constructor() {
        // code here
    }

    insert(word: string): void {
        // code here
    }

    search(word: string): boolean {
        // code here
        return false;
    }

    startsWith(prefix: string): boolean {
        // code here
        return false;
    }
}

// Skipped when tests.ts imports this file
if (process.argv[1] === import.meta.filename) {
    const trie = new Trie();
    trie.insert("apple");
    console.log(trie.search("apple"));
    console.log(trie.search("app"));
    console.log(trie.startsWith("app"));
    trie.insert("app");
    console.log(trie.search("app"));
}
