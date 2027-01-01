import assert from "node:assert/strict";
import { test } from "node:test";
import { calcEquation } from "./main.ts";

// Decimals can be off by a tiny amount
function isClose(a: number[], b: number[]): boolean {
    return a.length === b.length && a.every((num, i) => Math.abs(num - b[i]) < 1e-5);
}

test("examples", () => {
    assert.ok(isClose(calcEquation([["a", "b"], ["b", "c"]], [2, 3], [["a", "c"], ["b", "a"], ["a", "e"], ["a", "a"], ["x", "x"]]), [6, 0.5, -1, 1, -1]));
    assert.ok(isClose(calcEquation([["a", "b"], ["b", "c"], ["bc", "cd"]], [1.5, 2.5, 5], [["a", "c"], ["c", "b"], ["bc", "cd"], ["cd", "bc"]]), [3.75, 0.4, 5, 0.2]));
    assert.ok(isClose(calcEquation([["a", "b"]], [0.5], [["a", "b"], ["b", "a"], ["a", "c"], ["x", "y"]]), [0.5, 2, -1, -1]));
});

test("edges", () => {
    assert.ok(isClose(calcEquation([["a", "b"], ["c", "d"]], [2, 4], [["a", "d"], ["d", "c"]]), [-1, 0.25])); // Two groups that never meet
    assert.ok(isClose(calcEquation([["a", "b"], ["c", "b"], ["c", "d"]], [2, 4, 8], [["a", "d"], ["d", "a"]]), [4, 0.25]));
});

test("more edges", () => {
    assert.ok(isClose(calcEquation([["a", "b"], ["b", "c"], ["c", "d"], ["d", "e"]], [2, 2, 2, 2], [["a", "e"], ["e", "a"], ["b", "d"]]), [16, 0.0625, 4])); // Four steps
    assert.ok(isClose(calcEquation([["a", "b"]], [4], [["b", "b"], ["c", "c"]]), [1, -1])); // Only a known name divided by itself is 1
    assert.ok(isClose(calcEquation([["a", "b"], ["a", "c"]], [2, 8], [["b", "c"], ["c", "b"]]), [4, 0.25])); // Has to go through a
});
