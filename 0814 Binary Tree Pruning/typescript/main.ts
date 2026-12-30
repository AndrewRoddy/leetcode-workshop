import { TreeNode, makeTree, treeValues } from "./tree.ts";

export function pruneTree(root: TreeNode | null): TreeNode | null {
    // code here
    return null;
}

// Skipped when tests.ts imports this file
if (process.argv[1] === import.meta.filename) {
    console.log(treeValues(pruneTree(makeTree([1, null, 0, 0, 1]))));
}
