export class MyHashMap {
    constructor() {
        // code here
    }

    put(key: number, value: number): void {
        // code here
    }

    get(key: number): number {
        // code here
        return 0;
    }

    remove(key: number): void {
        // code here
    }
}

// Skipped when tests.ts imports this file
if (process.argv[1] === import.meta.filename) {
    const map = new MyHashMap();
    map.put(1, 1);
    map.put(2, 2);
    console.log(map.get(1));
    console.log(map.get(3));
    map.put(2, 1);
    console.log(map.get(2));
    map.remove(2);
    console.log(map.get(2));
}
