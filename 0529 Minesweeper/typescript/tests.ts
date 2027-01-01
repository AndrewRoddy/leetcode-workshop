import assert from "node:assert/strict";
import { test } from "node:test";
import { isDeepStrictEqual } from "node:util";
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

test("more edges", () => {
    assert.deepEqual(updateBoard([["E", "E", "E"], ["E", "E", "E"], ["E", "E", "M"]], [0, 0]), [["B", "B", "B"], ["B", "1", "1"], ["B", "1", "M"]]); // A mine on the corner counts
    assert.deepEqual(updateBoard([["E", "M", "E"]], [0, 0]), [["1", "M", "E"]]);
    assert.deepEqual(updateBoard([["E", "E", "M", "E", "E"]], [0, 0]), [["B", "1", "M", "E", "E"]]); // Can't get past the mine
});

test("biggest", () => {
    // 50 by 50, the most LeetCode allows. No mines, so everything is revealed
    const board: string[][] = Array.from({ length: 50 }, () => Array(50).fill("E"));
    const expected: string[][] = Array.from({ length: 50 }, () => Array(50).fill("B"));
    // deepEqual takes too long to show the difference between lists this long
    assert.ok(isDeepStrictEqual(updateBoard(board, [25, 25]), expected));
});
