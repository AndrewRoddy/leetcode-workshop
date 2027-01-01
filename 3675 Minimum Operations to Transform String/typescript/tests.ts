import assert from "node:assert/strict";
import { test } from "node:test";
import { minOperations } from "./main.ts";

test("examples", () => {
    assert.equal(minOperations("yz"), 2);
    assert.equal(minOperations("a"), 0);
});

test("edges", () => {
    assert.equal(minOperations("aaaaaaaaaa"), 0);
    assert.equal(minOperations("z"), 1);
    assert.equal(minOperations("b"), 25);
    assert.equal(minOperations("zab"), 25); // Smallest letter isn't first
    assert.equal(minOperations("abcz"), 25);
});

test("more edges", () => {
    assert.equal(minOperations("az"), 1);
    assert.equal(minOperations("mz"), 14);
    assert.equal(minOperations("zzzzb"), 25); // Smallest letter at the end
});

test("biggest", () => {
    // 500,000 letters, the most LeetCode allows. Only the last one isn't an a
    const s = "a".repeat(499999) + "b";
    assert.equal(minOperations(s), 25);
});
