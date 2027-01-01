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

test("more edges", () => {
    assert.equal(isSubsequence("aaa", "aabaa"), true);
    assert.equal(isSubsequence("aaaaa", "aabaa"), false); // One a short
    assert.equal(isSubsequence("b", "abc"), true);
    assert.equal(isSubsequence("abc", "abcd"), true);
});

test("biggest", () => {
    // The longest strings LeetCode allows
    const s = "a".repeat(50) + "b".repeat(50);
    const t = "a".repeat(5000) + "b".repeat(5000);
    assert.equal(isSubsequence(s, t), true);
});

test("biggest wrong order", () => {
    const s = "b".repeat(50) + "a".repeat(50);
    const t = "a".repeat(5000) + "b".repeat(5000);
    assert.equal(isSubsequence(s, t), false);
});
