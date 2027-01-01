import assert from "node:assert/strict";
import { test } from "node:test";
import { minimumDeleteSum } from "./main.ts";

test("examples", () => {
    assert.equal(minimumDeleteSum("sea", "eat"), 231);
    assert.equal(minimumDeleteSum("delete", "leet"), 403);
});

test("edges", () => {
    assert.equal(minimumDeleteSum("abc", "abc"), 0);
    assert.equal(minimumDeleteSum("a", "b"), 195); // Nothing in common
    assert.equal(minimumDeleteSum("ab", "ba"), 194); // Keep the b, it costs more
});

test("more edges", () => {
    assert.equal(minimumDeleteSum("a", "aa"), 97);
    assert.equal(minimumDeleteSum("abcd", "dcba"), 588); // Keep the d, it costs the most
    assert.equal(minimumDeleteSum("ccaccjp", "fwosarcwge"), 1399);
});

test("big", () => {
    // 500 letters each, with nothing in common. Too slow without saving earlier answers
    // LeetCode allows 1000, but that can crash recursive Python solutions on Windows
    const s1 = "a".repeat(500);
    const s2 = "b".repeat(500);
    assert.equal(minimumDeleteSum(s1, s2), 97500);
});

test("big shared", () => {
    // Every a is shared, and nothing else is
    const s1 = "ab".repeat(250);
    const s2 = "ac".repeat(250);
    assert.equal(minimumDeleteSum(s1, s2), 49250);
});
