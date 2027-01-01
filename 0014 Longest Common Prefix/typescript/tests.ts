import assert from "node:assert/strict";
import { test } from "node:test";
import { longestCommonPrefix } from "./main.ts";

test("examples", () => {
    assert.equal(longestCommonPrefix(["flower", "flow", "flight"]), "fl");
    assert.equal(longestCommonPrefix(["dog", "racecar", "car"]), "");
});

test("edges", () => {
    assert.equal(longestCommonPrefix(["alone"]), "alone");
    assert.equal(longestCommonPrefix(["", "b"]), "");
    assert.equal(longestCommonPrefix(["ab", "a"]), "a"); // The whole second string
    assert.equal(longestCommonPrefix(["same", "same", "same"]), "same");
    assert.equal(longestCommonPrefix(["cir", "car"]), "c");
});

test("more edges", () => {
    assert.equal(longestCommonPrefix(["xab", "yab"]), ""); // They share an end, not a start
    assert.equal(longestCommonPrefix(["abcd", "ab", "abce"]), "ab");
    assert.equal(longestCommonPrefix(["abab", "aba", "abc"]), "ab");
    assert.equal(longestCommonPrefix(["flower", "flower", "flowed"]), "flowe");
    assert.equal(longestCommonPrefix(["a", ""]), "");
});
