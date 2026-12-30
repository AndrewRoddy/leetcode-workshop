import assert from "node:assert/strict";
import { test } from "node:test";
import { canVisitAllRooms } from "./main.ts";

test("examples", () => {
    assert.equal(canVisitAllRooms([[1], [2], [3], []]), true);
    assert.equal(canVisitAllRooms([[1, 3], [3, 0, 1], [2], [0]]), false);
});

test("edges", () => {
    assert.equal(canVisitAllRooms([[], []]), false);
    assert.equal(canVisitAllRooms([[1], [0]]), true);
    assert.equal(canVisitAllRooms([[3], [], [1], [2]]), true);
    assert.equal(canVisitAllRooms([[1], [0], [3], [2]]), false); // 2 and 3 only open each other
});
