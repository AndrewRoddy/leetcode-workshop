// LeetCode's graph node
export class Node {
    val: number;
    neighbors: Node[];
    constructor(val?: number, neighbors?: Node[]) {
        this.val = val ?? 0;
        this.neighbors = neighbors ?? [];
    }
}

export function cloneGraph(node: Node | null): Node | null {
    // code here
    return null;
}

// Skipped when tests.ts imports this file
if (process.argv[1] === import.meta.filename) {
    const one = new Node(1);
    const two = new Node(2, [one]);
    one.neighbors.push(two);

    const copy = cloneGraph(one);
    console.log(copy && `${copy.val} is next to ${copy.neighbors[0].val}`);
}
