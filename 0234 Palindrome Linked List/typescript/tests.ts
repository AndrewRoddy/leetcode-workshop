import assert from "node:assert/strict";
import { test } from "node:test";
import { makeList } from "./linked-list.ts";
import { isPalindrome } from "./main.ts";

test("examples", () => {
    assert.equal(isPalindrome(makeList([1, 2, 2, 1])), true);
    assert.equal(isPalindrome(makeList([1, 2])), false);
});

test("edges", () => {
    assert.equal(isPalindrome(makeList([1])), true);
    assert.equal(isPalindrome(makeList([1, 2, 1])), true);
    assert.equal(isPalindrome(makeList([1, 2, 3, 1])), false);
    assert.equal(isPalindrome(makeList([1, 1, 2, 1])), false);
});

test("more edges", () => {
    assert.equal(isPalindrome(makeList([1, 2, 1, 2])), false); // The halves match, but not backwards
    assert.equal(isPalindrome(makeList([1, 0, 0])), false);
    assert.equal(isPalindrome(makeList([1, 0, 2])), false);
});

test("biggest", () => {
    // 100,000 nodes, the most LeetCode allows
    const values = Array.from({ length: 100000 }, (_, i) => i < 50000 ? i % 10 : (99999 - i) % 10);
    assert.equal(isPalindrome(makeList(values)), true);
});

test("one different", () => {
    // Only the last node is different
    const values = Array.from({ length: 100000 }, (_, i) => i === 99999 ? 1 : 0);
    assert.equal(isPalindrome(makeList(values)), false);
});
