import assert from "node:assert/strict";
import { test } from "node:test";
import { minAddToMakeValid } from "./main.ts";

test("examples", () => {
    assert.equal(minAddToMakeValid("())"), 1);
    assert.equal(minAddToMakeValid("((("), 3);
});

test("edges", () => {
    assert.equal(minAddToMakeValid("()"), 0);
    assert.equal(minAddToMakeValid(")("), 2); // Even, but in the wrong order
    assert.equal(minAddToMakeValid("()))(("), 4);
});

test("more edges", () => {
    assert.equal(minAddToMakeValid("(()"), 1);
    assert.equal(minAddToMakeValid("())("), 2);
    assert.equal(minAddToMakeValid("))(("), 4);
    assert.equal(minAddToMakeValid("(())()"), 0);
});

test("biggest", () => {
    // 1000 brackets, the most LeetCode allows
    const s = ")".repeat(500) + "(".repeat(500);
    assert.equal(minAddToMakeValid(s), 1000);
});

test("biggest valid", () => {
    const s = "(".repeat(500) + ")".repeat(500);
    assert.equal(minAddToMakeValid(s), 0);
});
