import assert from "node:assert/strict";
import { test } from "node:test";
import { findJudge } from "./main.ts";

test("examples", () => {
    assert.equal(findJudge(2, [[1, 2]]), 2);
    assert.equal(findJudge(3, [[1, 3], [2, 3]]), 3);
    assert.equal(findJudge(3, [[1, 3], [2, 3], [3, 1]]), -1);
});

test("edges", () => {
    assert.equal(findJudge(1, []), 1); // Nobody else has to trust them
    assert.equal(findJudge(2, []), -1);
    assert.equal(findJudge(3, [[1, 2], [2, 3]]), -1);
    assert.equal(findJudge(4, [[1, 3], [1, 4], [2, 3], [2, 4], [4, 3]]), 3);
});

test("more edges", () => {
    assert.equal(findJudge(4, [[1, 2], [3, 2]]), -1); // 4 doesn't trust anyone, but 4 isn't trusted either
    assert.equal(findJudge(3, [[1, 2], [3, 2], [2, 1]]), -1); // Everyone trusts 2, but 2 trusts 1
});

test("biggest", () => {
    // 1000 people, the most LeetCode allows. Everyone trusts the last one
    const trust = Array.from({ length: 999 }, (_, i) => [i + 1, 1000]);
    assert.equal(findJudge(1000, trust), 1000);
});
