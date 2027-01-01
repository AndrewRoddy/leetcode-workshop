import assert from "node:assert/strict";
import { test } from "node:test";
import { isValid } from "./main.ts";

test("examples", () => {
    assert.equal(isValid("()"), true);
    assert.equal(isValid("()[]{}"), true);
    assert.equal(isValid("(]"), false);
    assert.equal(isValid("([])"), true);
});

test("edges", () => {
    assert.equal(isValid("("), false); // Never closed
    assert.equal(isValid(")"), false);
    assert.equal(isValid("([)]"), false); // Closed in the wrong order
    assert.equal(isValid("(("), false);
    assert.equal(isValid("{[()()]}"), true);
});

test("more edges", () => {
    assert.equal(isValid("){"), false);
    assert.equal(isValid("}{"), false); // One of each, in the wrong order
    assert.equal(isValid("()]"), false); // An extra one at the end
    assert.equal(isValid("[({})]"), true);
    assert.equal(isValid("(()"), false);
});

test("biggest", () => {
    // 10,000 brackets, the most LeetCode allows
    const s = "(".repeat(5000) + ")".repeat(5000);
    assert.equal(isValid(s), true);
});

test("biggest wrong end", () => {
    // Only the last bracket is wrong
    const s = "(".repeat(5000) + ")".repeat(4999) + "]";
    assert.equal(isValid(s), false);
});
