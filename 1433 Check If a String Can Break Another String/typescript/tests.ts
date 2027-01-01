import assert from "node:assert/strict";
import { test } from "node:test";
import { checkIfCanBreak } from "./main.ts";

test("examples", () => {
    assert.equal(checkIfCanBreak("abc", "xya"), true);
    assert.equal(checkIfCanBreak("abe", "acd"), false);
    assert.equal(checkIfCanBreak("leetcodee", "interview"), true);
});

test("edges", () => {
    assert.equal(checkIfCanBreak("a", "a"), true);
    assert.equal(checkIfCanBreak("z", "a"), true); // s1 breaks s2
    assert.equal(checkIfCanBreak("az", "bb"), false);
});

test("more edges", () => {
    assert.equal(checkIfCanBreak("yopumzgd", "pamntyya"), true);
    assert.equal(checkIfCanBreak("qvzodmpcmcwi", "jyzhkdsmmlai"), false);
    assert.equal(checkIfCanBreak("aab", "bba"), true); // s2 breaks s1
    assert.equal(checkIfCanBreak("abz", "bcc"), false);
});

test("biggest", () => {
    // 100,000 letters, the most LeetCode allows
    const s1 = "ba".repeat(50000);
    const s2 = "cb".repeat(50000);
    assert.equal(checkIfCanBreak(s1, s2), true);
});

test("biggest neither", () => {
    const s1 = "az".repeat(50000);
    const s2 = "b".repeat(100000);
    assert.equal(checkIfCanBreak(s1, s2), false);
});
