import assert from "node:assert/strict";
import { test } from "node:test";
import { Node, maxDepth } from "./main.ts";

test("examples", () => {
    const three = new Node(3, [new Node(5), new Node(6)]);
    assert.equal(maxDepth(new Node(1, [three, new Node(2), new Node(4)])), 3);
    assert.equal(maxDepth(new Node(1)), 1);
});

test("edges", () => {
    assert.equal(maxDepth(null), 0);
    assert.equal(maxDepth(new Node(1, [new Node(2), new Node(3), new Node(4)])), 2);
});

test("long chain", () => {
    let chain = new Node(1);
    for (let i = 2; i <= 1000; i++) chain = new Node(i, [chain]);
    assert.equal(maxDepth(chain), 1000);
});

test("deepest on the right", () => {
    // The deepest one isn't under the first child
    const four = new Node(4, [new Node(5, [new Node(6)])]);
    assert.equal(maxDepth(new Node(1, [new Node(2), new Node(3), four])), 4);
});

test("widest", () => {
    // 10,000 nodes, the most LeetCode allows. All but the first are on one level
    const children = Array.from({ length: 9999 }, (_, i) => new Node(i));
    assert.equal(maxDepth(new Node(1, children)), 2);
});
