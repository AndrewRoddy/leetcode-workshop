import assert from "node:assert/strict";
import { test } from "node:test";
import { twoCitySchedCost } from "./main.ts";

test("examples", () => {
    assert.equal(twoCitySchedCost([[10, 20], [30, 200], [400, 50], [30, 20]]), 110);
    assert.equal(twoCitySchedCost([[259, 770], [448, 54], [926, 667], [184, 139], [840, 118], [577, 469]]), 1859);
});

test("edges", () => {
    assert.equal(twoCitySchedCost([[1, 100], [2, 3]]), 4); // Both prefer A, but one has to go to B
    assert.equal(twoCitySchedCost([[5, 5], [5, 5]]), 10);
    assert.equal(twoCitySchedCost([[515, 563], [451, 713], [537, 709], [343, 819], [855, 779], [457, 60], [650, 359], [631, 42]]), 3086);
});
