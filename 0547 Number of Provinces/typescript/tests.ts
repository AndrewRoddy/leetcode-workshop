import assert from "node:assert/strict";
import { test } from "node:test";
import { findCircleNum } from "./main.ts";

test("examples", () => {
    assert.equal(findCircleNum([[1, 1, 0], [1, 1, 0], [0, 0, 1]]), 2);
    assert.equal(findCircleNum([[1, 0, 0], [0, 1, 0], [0, 0, 1]]), 3);
});

test("edges", () => {
    assert.equal(findCircleNum([[1]]), 1);
    assert.equal(findCircleNum([[1, 0, 0, 1], [0, 1, 1, 0], [0, 1, 1, 1], [1, 0, 1, 1]]), 1); // 0 reaches 1 through 3 and 2
    assert.equal(findCircleNum([[1, 1], [1, 1]]), 1);
});
