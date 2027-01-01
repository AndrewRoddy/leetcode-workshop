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

test("more edges", () => {
    assert.equal(canVisitAllRooms([[2], [], [1]]), true);
    assert.equal(canVisitAllRooms([[1, 2], [], []]), true);
    assert.equal(canVisitAllRooms([[1], [], [1]]), false); // Nobody has the key to 2
});

test("biggest", () => {
    // 1000 rooms, the most LeetCode allows. Each has the key to the next one
    const rooms = Array.from({ length: 1000 }, (_, i) => [(i + 1) % 1000]);
    assert.equal(canVisitAllRooms(rooms), true);
});

test("last room locked", () => {
    // The keys loop back before reaching the last room
    const rooms = Array.from({ length: 1000 }, (_, i) => [(i + 1) % 999]);
    assert.equal(canVisitAllRooms(rooms), false);
});
