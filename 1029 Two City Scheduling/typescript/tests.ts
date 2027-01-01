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

test("more edges", () => {
    assert.equal(twoCitySchedCost([[1, 2], [1, 1000]]), 3); // Cheapest for both is A, so give it to the one who saves more
    assert.equal(twoCitySchedCost([[10, 1], [10, 2], [10, 3], [10, 4]]), 23);
});

test("biggest", () => {
    // 100 people, the most LeetCode allows. 2 * (1 + 2 + ... + 50)
    const costs = Array.from({ length: 100 }, (_, i) => [i + 1, 100 - i]);
    assert.equal(twoCitySchedCost(costs), 2550);
});
