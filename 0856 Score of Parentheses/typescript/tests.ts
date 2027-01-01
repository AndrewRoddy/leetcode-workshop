import assert from "node:assert/strict";
import { test } from "node:test";
import { scoreOfParentheses } from "./main.ts";

test("examples", () => {
    assert.equal(scoreOfParentheses("()"), 1);
    assert.equal(scoreOfParentheses("(())"), 2);
    assert.equal(scoreOfParentheses("()()"), 2);
});

test("edges", () => {
    assert.equal(scoreOfParentheses("(()(()))"), 6); // 2 * (1 + 2 * 1)
    assert.equal(scoreOfParentheses("((()))()"), 5);
    assert.equal(scoreOfParentheses("(()())"), 4);
});

test("more edges", () => {
    assert.equal(scoreOfParentheses("(())()"), 3);
    assert.equal(scoreOfParentheses("((()()))"), 8);
    assert.equal(scoreOfParentheses("()(())(()())"), 7);
});

test("deepest", () => {
    // 50 brackets, the most LeetCode allows. Doubles 24 times
    const s = "(".repeat(25) + ")".repeat(25);
    assert.equal(scoreOfParentheses(s), 16777216);
});

test("widest", () => {
    const s = "()".repeat(25);
    assert.equal(scoreOfParentheses(s), 25);
});
