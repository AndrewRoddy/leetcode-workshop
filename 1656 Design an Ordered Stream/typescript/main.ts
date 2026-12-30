export class OrderedStream {
    constructor(n: number) {
        // code here
    }

    insert(idKey: number, value: string): string[] {
        // code here
        return [];
    }
}

// Skipped when tests.ts imports this file
if (process.argv[1] === import.meta.filename) {
    const stream = new OrderedStream(5);
    console.log(stream.insert(3, "ccccc"));
    console.log(stream.insert(1, "aaaaa"));
    console.log(stream.insert(2, "bbbbb"));
    console.log(stream.insert(5, "eeeee"));
    console.log(stream.insert(4, "ddddd"));
}
