import assert from "node:assert/strict";
import { test } from "node:test";
import { updateBoard } from "./main.ts";

test("examples", () => {
    assert.deepEqual(updateBoard([["E", "E", "E", "E", "E"], ["E", "E", "M", "E", "E"], ["E", "E", "E", "E", "E"], ["E", "E", "E", "E", "E"]], [3, 0]), [["B", "1", "E", "1", "B"], ["B", "1", "M", "1", "B"], ["B", "1", "1", "1", "B"], ["B", "B", "B", "B", "B"]]);
    assert.deepEqual(updateBoard([["B", "1", "E", "1", "B"], ["B", "1", "M", "1", "B"], ["B", "1", "1", "1", "B"], ["B", "B", "B", "B", "B"]], [1, 2]), [["B", "1", "E", "1", "B"], ["B", "1", "X", "1", "B"], ["B", "1", "1", "1", "B"], ["B", "B", "B", "B", "B"]]);
});

test("edges", () => {
    assert.deepEqual(updateBoard([["E"]], [0, 0]), [["B"]]);
    assert.deepEqual(updateBoard([["M"]], [0, 0]), [["X"]]);
    assert.deepEqual(updateBoard([["M", "E"], ["E", "M"]], [0, 1]), [["M", "2"], ["E", "M"]]); // Next to a mine, so nothing else is revealed
    assert.deepEqual(updateBoard([["M", "M", "M"], ["M", "E", "M"], ["M", "M", "M"]], [1, 1]), [["M", "M", "M"], ["M", "8", "M"], ["M", "M", "M"]]);
});
