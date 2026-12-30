import assert from "node:assert/strict";
import { test } from "node:test";
import { isSubsequence } from "./main.ts";

test("examples", () => {
    assert.equal(isSubsequence("abc", "ahbgdc"), true);
    assert.equal(isSubsequence("axc", "ahbgdc"), false);
});

test("edges", () => {
    assert.equal(isSubsequence("", "abc"), true);
    assert.equal(isSubsequence("a", ""), false);
    assert.equal(isSubsequence("", ""), true);
    assert.equal(isSubsequence("acb", "ahbgdc"), false); // Right letters, wrong order
    assert.equal(isSubsequence("aa", "a"), false);
});
