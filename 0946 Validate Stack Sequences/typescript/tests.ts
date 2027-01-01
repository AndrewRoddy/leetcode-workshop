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

test("more edges", () => {
    assert.equal(validateStackSequences([1, 2], [2, 1]), true);
    assert.equal(validateStackSequences([1, 2, 3, 4], [2, 4, 3, 1]), true);
    assert.equal(validateStackSequences([1, 2, 3, 4], [4, 1, 2, 3]), false);
    assert.equal(validateStackSequences([2, 1, 0], [1, 2, 0]), true);
});

test("biggest", () => {
    // 1000 numbers, the most LeetCode allows, popped in the opposite order
    const pushed = Array.from({ length: 1000 }, (_, i) => i);
    const popped = Array.from({ length: 1000 }, (_, i) => 999 - i);
    assert.equal(validateStackSequences(pushed, popped), true);
});

test("biggest wrong order", () => {
    // After popping the 999, the 998 has to come before the 0
    const pushed = Array.from({ length: 1000 }, (_, i) => i);
    const popped = Array.from({ length: 1000 }, (_, i) => i === 0 ? 999 : i - 1);
    assert.equal(validateStackSequences(pushed, popped), false);
});
