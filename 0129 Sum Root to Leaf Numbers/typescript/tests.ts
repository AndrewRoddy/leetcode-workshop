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
