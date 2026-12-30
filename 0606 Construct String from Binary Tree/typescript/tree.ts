// LeetCode's tree node
export class TreeNode {
    val: number;
    left: TreeNode | null;
    right: TreeNode | null;
    constructor(val?: number, left?: TreeNode | null, right?: TreeNode | null) {
        this.val = val ?? 0;
        this.left = left ?? null;
        this.right = right ?? null;
    }
}

// Builds a tree from LeetCode's format, like [4, 2, 7, null, 3]
export function makeTree(values: (number | null)[]): TreeNode | null {
    const nodes = values.map((value) => (value === null ? null : new TreeNode(value)));
    let next = 1;
    for (const node of nodes) {
        if (node === null) continue;
        node.left = nodes[next++] ?? null;
        node.right = nodes[next++] ?? null;
    }
    return nodes[0] ?? null;
}

// Turns a tree back into LeetCode's format
export function treeValues(root: TreeNode | null): (number | null)[] {
    const values: (number | null)[] = [];
    const nodes = [root];
    for (const node of nodes) {
        values.push(node === null ? null : node.val);
        if (node !== null) nodes.push(node.left, node.right);
    }
    while (values.length > 0 && values[values.length - 1] === null) values.pop();
    return values;
}
