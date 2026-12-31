// LeetCode's n-ary tree node
export class Node {
    val: number;
    children: Node[];
    constructor(val?: number, children?: Node[]) {
        this.val = val ?? 0;
        this.children = children ?? [];
    }
}

export function maxDepth(root: Node | null): number {
    // code here
    return 0;
}

// Skipped when tests.ts imports this file
if (process.argv[1] === import.meta.filename) {
    const three = new Node(3, [new Node(5), new Node(6)]);
    console.log(maxDepth(new Node(1, [three, new Node(2), new Node(4)])));
}
