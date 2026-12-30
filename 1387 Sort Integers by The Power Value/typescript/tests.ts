import assert from "node:assert/strict";
import { test } from "node:test";
import { getKth } from "./main.ts";

test("examples", () => {
    assert.equal(getKth(12, 15, 2), 13);
    assert.equal(getKth(7, 11, 4), 7);
});

test("edges", () => {
    assert.equal(getKth(1, 1, 1), 1);
    assert.equal(getKth(10, 20, 5), 13);
    assert.equal(getKth(1, 1000, 777), 570);
});
