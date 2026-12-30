import assert from "node:assert/strict";
import { test } from "node:test";
import { countComponents } from "./main.ts";

test("examples", () => {
    assert.equal(countComponents(5, [[0, 1], [1, 2], [3, 4]]), 2);
    assert.equal(countComponents(5, [[0, 1], [1, 2], [2, 3], [3, 4]]), 1);
});

test("edges", () => {
    assert.equal(countComponents(4, [[2, 3]]), 3);
    assert.equal(countComponents(3, [[0, 1], [0, 2], [1, 2]]), 1); // A loop
    assert.equal(countComponents(4, [[0, 1], [2, 3], [1, 2]]), 1); // The last edge joins two groups
});
