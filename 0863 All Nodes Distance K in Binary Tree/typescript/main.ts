import { TreeNode, makeTree } from "./tree.ts";

export function distanceK(root: TreeNode | null, target: TreeNode | null, k: number): number[] {
    // code here
    return [];
}

// Skipped when tests.ts imports this file
if (process.argv[1] === import.meta.filename) {
    const root = makeTree([3, 5, 1, 6, 2, 0, 8, null, null, 7, 4])!;
    console.log(distanceK(root, root.left, 2));
}
