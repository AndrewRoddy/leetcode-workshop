import assert from "node:assert/strict";
import { test } from "node:test";
import { diameterOfBinaryTree } from "./main.ts";
import { makeTree } from "./tree.ts";

test("examples", () => {
    assert.equal(diameterOfBinaryTree(makeTree([1, 2, 3, 4, 5])), 3);
    assert.equal(diameterOfBinaryTree(makeTree([1, 2])), 1);
});

test("edges", () => {
    assert.equal(diameterOfBinaryTree(makeTree([1])), 0);
    assert.equal(diameterOfBinaryTree(makeTree([1, null, 2, null, 3])), 2);
    assert.equal(diameterOfBinaryTree(makeTree([1, 2, null, 3, 4, 5, null, null, 6, 7, null, null, 8])), 6); // The longest path misses the root
});

test("more edges", () => {
    assert.equal(diameterOfBinaryTree(makeTree([1, 2, null, 3, 4, 5, null, null, 6])), 4); // The longest path is under the 2
});

test("long chain", () => {
    const values: (number | null)[] = [0];
    for (let i = 1; i < 1000; i++) values.push(null, i % 100);
    assert.equal(diameterOfBinaryTree(makeTree(values)), 999);
});

test("full tree", () => {
    // 10 levels, so the longest path goes down 9 on each side
    const values = Array.from({ length: 1023 }, (_, i) => i % 100);
    assert.equal(diameterOfBinaryTree(makeTree(values)), 18);
});
