import { TreeNode, makeTree } from "./tree.ts";

export function rightSideView(root: TreeNode | null): number[] {
    // code here
    return [];
}

// Skipped when tests.ts imports this file
if (process.argv[1] === import.meta.filename) {
    console.log(rightSideView(makeTree([1, 2, 3, null, 5, null, 4])));
}
