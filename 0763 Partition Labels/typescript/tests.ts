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
