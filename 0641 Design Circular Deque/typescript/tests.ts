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

test("room for one", () => {
    const deque = new MyCircularDeque(1);
    assert.equal(deque.insertFront(0), true);
    assert.equal(deque.getFront(), 0);
    assert.equal(deque.getRear(), 0); // The same one
    assert.equal(deque.isFull(), true);
    assert.equal(deque.insertLast(4), false);
    assert.equal(deque.deleteLast(), true);
    assert.equal(deque.insertLast(7), true);
    assert.equal(deque.getFront(), 7);
});

test("front wraps around", () => {
    const deque = new MyCircularDeque(3);
    assert.equal(deque.insertFront(1), true);
    assert.equal(deque.insertFront(2), true);
    assert.equal(deque.insertLast(3), true);
    assert.equal(deque.getFront(), 2);
    assert.equal(deque.getRear(), 3);
    assert.equal(deque.deleteFront(), true);
    assert.equal(deque.getFront(), 1);
    assert.equal(deque.deleteLast(), true);
    assert.equal(deque.getRear(), 1);
    assert.equal(deque.insertFront(4), true);
    assert.equal(deque.insertFront(5), true);
    assert.equal(deque.isFull(), true);
    assert.equal(deque.getFront(), 5);
    assert.equal(deque.getRear(), 1);
});

test("biggest", () => {
    // Room for 1000, the most LeetCode allows. Then the first 300 move to the back
    const deque = new MyCircularDeque(1000);
    for (let i = 0; i < 1000; i++) assert.equal(deque.insertLast(i), true);
    assert.equal(deque.isFull(), true);
    for (let i = 0; i < 300; i++) {
        assert.equal(deque.getFront(), i);
        assert.equal(deque.deleteFront(), true);
        assert.equal(deque.insertLast(i), true);
    }
    assert.equal(deque.getFront(), 300);
    assert.equal(deque.getRear(), 299);
});
