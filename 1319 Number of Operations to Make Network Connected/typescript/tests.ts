import assert from "node:assert/strict";
import { test } from "node:test";
import { makeConnected } from "./main.ts";

test("examples", () => {
    assert.equal(makeConnected(4, [[0, 1], [0, 2], [1, 2]]), 1);
    assert.equal(makeConnected(6, [[0, 1], [0, 2], [0, 3], [1, 2], [1, 3]]), 2);
    assert.equal(makeConnected(6, [[0, 1], [0, 2], [0, 3], [1, 2]]), -1);
});

test("edges", () => {
    assert.equal(makeConnected(2, [[0, 1]]), 0); // Already connected
    assert.equal(makeConnected(5, [[0, 1], [0, 2], [3, 4], [2, 3]]), 0);
    assert.equal(makeConnected(3, [[0, 1]]), -1);
});
