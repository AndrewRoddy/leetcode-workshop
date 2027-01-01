import assert from "node:assert/strict";
import { test } from "node:test";
import { OrderedStream } from "./main.ts";

test("examples", () => {
    const stream = new OrderedStream(5);
    assert.deepEqual(stream.insert(3, "ccccc"), []);
    assert.deepEqual(stream.insert(1, "aaaaa"), ["aaaaa"]);
    assert.deepEqual(stream.insert(2, "bbbbb"), ["bbbbb", "ccccc"]);
    assert.deepEqual(stream.insert(5, "eeeee"), []);
    assert.deepEqual(stream.insert(4, "ddddd"), ["ddddd", "eeeee"]);
});

test("one value", () => {
    const stream = new OrderedStream(1);
    assert.deepEqual(stream.insert(1, "hello"), ["hello"]);
});

test("backwards", () => {
    const stream = new OrderedStream(3);
    assert.deepEqual(stream.insert(3, "ccccc"), []);
    assert.deepEqual(stream.insert(2, "bbbbb"), []);
    assert.deepEqual(stream.insert(1, "aaaaa"), ["aaaaa", "bbbbb", "ccccc"]);
});

// A different five letter word for every id
function word(id: number): string {
    return String(id).padStart(5, "0").replace(/\d/g, (digit) => "abcdefghij".charAt(Number(digit)));
}

test("biggest, backwards", () => {
    // 1000 values, the most LeetCode allows. Nothing comes out until the last one
    const stream = new OrderedStream(1000);
    for (let id = 1000; id > 1; id--) assert.deepEqual(stream.insert(id, word(id)), []);
    assert.deepEqual(stream.insert(1, word(1)), Array.from({ length: 1000 }, (_, i) => word(i + 1)));
});

test("biggest, in order", () => {
    // Each value comes straight out
    const stream = new OrderedStream(1000);
    for (let id = 1; id <= 1000; id++) assert.deepEqual(stream.insert(id, word(id)), [word(id)]);
});
