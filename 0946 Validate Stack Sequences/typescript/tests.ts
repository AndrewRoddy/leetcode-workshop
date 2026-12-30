import assert from "node:assert/strict";
import { test } from "node:test";
import { validateStackSequences } from "./main.ts";

test("examples", () => {
    assert.equal(validateStackSequences([1, 2, 3, 4, 5], [4, 5, 3, 2, 1]), true);
    assert.equal(validateStackSequences([1, 2, 3, 4, 5], [4, 3, 5, 1, 2]), false);
});

test("edges", () => {
    assert.equal(validateStackSequences([0], [0]), true);
    assert.equal(validateStackSequences([1, 2, 3], [1, 2, 3]), true); // Pop right after each push
    assert.equal(validateStackSequences([1, 2, 3], [3, 1, 2]), false);
});
