import assert from "node:assert/strict";
import { test } from "node:test";
import { MyHashMap } from "./main.ts";

test("examples", () => {
    const map = new MyHashMap();
    map.put(1, 1);
    map.put(2, 2);
    assert.equal(map.get(1), 1);
    assert.equal(map.get(3), -1);
    map.put(2, 1);
    assert.equal(map.get(2), 1);
    map.remove(2);
    assert.equal(map.get(2), -1);
});

test("edges", () => {
    const map = new MyHashMap();
    map.remove(5); // Removing a missing key does nothing
    map.put(0, 0);
    assert.equal(map.get(0), 0);
    map.put(1000000, 7);
    assert.equal(map.get(1000000), 7);
    assert.equal(map.get(0), 0);
});

test("possible collisions", () => {
    const map = new MyHashMap();
    map.put(1, 10);
    map.put(1001, 20);
    map.put(10001, 30);
    map.remove(1001);
    assert.equal(map.get(1), 10);
    assert.equal(map.get(1001), -1);
    assert.equal(map.get(10001), 30);
});

test("biggest", () => {
    // 3000 keys, spread over the whole range. Then half of them are removed
    const map = new MyHashMap();
    for (let i = 0; i < 3000; i++) map.put(i * 331, i);
    for (let i = 0; i < 3000; i += 2) map.remove(i * 331);
    for (let i = 0; i < 3000; i++) assert.equal(map.get(i * 331), i % 2 === 0 ? -1 : i);
});

test("put back", () => {
    const map = new MyHashMap();
    map.put(3, 4);
    map.remove(3);
    map.put(3, 5);
    assert.equal(map.get(3), 5);
    map.put(3, 0);
    assert.equal(map.get(3), 0); // A 0 isn't the same as missing
});
