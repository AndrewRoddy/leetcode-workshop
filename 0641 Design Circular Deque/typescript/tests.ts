import assert from "node:assert/strict";
import { test } from "node:test";
import { MyCircularDeque } from "./main.ts";

test("examples", () => {
    const deque = new MyCircularDeque(3);
    assert.equal(deque.insertLast(1), true);
    assert.equal(deque.insertLast(2), true);
    assert.equal(deque.insertFront(3), true);
    assert.equal(deque.insertFront(4), false);
    assert.equal(deque.getRear(), 2);
    assert.equal(deque.isFull(), true);
    assert.equal(deque.deleteLast(), true);
    assert.equal(deque.insertFront(4), true);
    assert.equal(deque.getFront(), 4);
});

test("empty", () => {
    const deque = new MyCircularDeque(2);
    assert.equal(deque.isEmpty(), true);
    assert.equal(deque.isFull(), false);
    assert.equal(deque.getFront(), -1);
    assert.equal(deque.getRear(), -1);
    assert.equal(deque.deleteFront(), false);
    assert.equal(deque.deleteLast(), false);
});

test("wraps around", () => {
    const deque = new MyCircularDeque(2);
    assert.equal(deque.insertLast(1), true);
    assert.equal(deque.insertLast(2), true);
    assert.equal(deque.deleteFront(), true);
    assert.equal(deque.insertLast(3), true);
    assert.equal(deque.getFront(), 2);
    assert.equal(deque.getRear(), 3);
    assert.equal(deque.insertLast(4), false);
    assert.equal(deque.deleteFront(), true);
    assert.equal(deque.deleteFront(), true);
    assert.equal(deque.isEmpty(), true);
});
