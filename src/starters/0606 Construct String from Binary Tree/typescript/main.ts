import { TreeNode, makeTree } from "./tree.ts";

export function tree2str(root: TreeNode | null): string {
    // code here
    return "";
}

// Skipped when tests.ts imports this file
if (process.argv[1] === import.meta.filename) {
    console.log(tree2str(makeTree([1, 2, 3, 4])));
}
