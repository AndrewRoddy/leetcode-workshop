import assert from "node:assert/strict";
import { test } from "node:test";
import { partitionLabels } from "./main.ts";

test("examples", () => {
    assert.deepEqual(partitionLabels("ababcbacadefegdehijhklij"), [9, 7, 8]);
    assert.deepEqual(partitionLabels("eccbbbbdec"), [10]);
});

test("edges", () => {
    assert.deepEqual(partitionLabels("a"), [1]);
    assert.deepEqual(partitionLabels("abc"), [1, 1, 1]);
    assert.deepEqual(partitionLabels("aaa"), [3]);
    assert.deepEqual(partitionLabels("caedbdedda"), [1, 9]);
});

test("more edges", () => {
    assert.deepEqual(partitionLabels("abcab"), [5]); // The c is inside
    assert.deepEqual(partitionLabels("aabbcc"), [2, 2, 2]);
    assert.deepEqual(partitionLabels("abacdc"), [3, 3]);
    assert.deepEqual(partitionLabels("qiejxqfnqceocmy"), [13, 1, 1]);
});

test("biggest", () => {
    // 500 letters, the most LeetCode allows
    const s = "a".repeat(250) + "b".repeat(250);
    assert.deepEqual(partitionLabels(s), [250, 250]);
});

test("biggest one part", () => {
    const s = "ab".repeat(250);
    assert.deepEqual(partitionLabels(s), [500]);
});
