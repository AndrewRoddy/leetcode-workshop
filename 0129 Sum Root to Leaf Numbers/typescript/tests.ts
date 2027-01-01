import assert from "node:assert/strict";
import { test } from "node:test";
import { sumNumbers } from "./main.ts";
import { makeTree } from "./tree.ts";

test("examples", () => {
    assert.equal(sumNumbers(makeTree([1, 2, 3])), 25);
    assert.equal(sumNumbers(makeTree([4, 9, 0, 5, 1])), 1026);
});

test("edges", () => {
    assert.equal(sumNumbers(makeTree([0])), 0);
    assert.equal(sumNumbers(makeTree([7])), 7);
    assert.equal(sumNumbers(makeTree([0, 1])), 1); // Starts with a 0
    assert.equal(sumNumbers(makeTree([1, 2, null, 3, null, 4])), 1234);
});

test("more edges", () => {
    assert.equal(sumNumbers(makeTree([1, 0])), 10);
    assert.equal(sumNumbers(makeTree([1, 0, 0])), 20);
    assert.equal(sumNumbers(makeTree([1, null, 5, 9])), 159);
    assert.equal(sumNumbers(makeTree([0, 0, 0])), 0);
});

test("long chain", () => {
    const values: (number | null)[] = [1];
    for (let i = 1; i < 9; i++) values.push(null, i + 1);
    assert.equal(sumNumbers(makeTree(values)), 123456789);
});

test("full tree", () => {
    // 32 leaves, and each one makes 111111
    const values = Array.from({ length: 63 }, (_, i) => 1);
    assert.equal(sumNumbers(makeTree(values)), 3555552);
});
