import { TreeNode, makeTree, treeValues } from "./tree.ts";

export function balanceBST(root: TreeNode | null): TreeNode | null {
    // code here
    return null;
}

// Skipped when tests.ts imports this file
if (process.argv[1] === import.meta.filename) {
    console.log(treeValues(balanceBST(makeTree([1, null, 2, null, 3, null, 4]))));
}
