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
