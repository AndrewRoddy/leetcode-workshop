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
