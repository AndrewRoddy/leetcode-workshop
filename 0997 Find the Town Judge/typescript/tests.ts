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
