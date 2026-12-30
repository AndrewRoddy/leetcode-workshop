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
