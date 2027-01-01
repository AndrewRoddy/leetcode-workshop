import assert from "node:assert/strict";
import { test } from "node:test";
import { Node, cloneGraph } from "./main.ts";

// Builds a graph from LeetCode's format, and returns every node in order
function makeGraph(neighbors: number[][]): Node[] {
    const nodes = neighbors.map((_, i) => new Node(i + 1));
    neighbors.forEach((values, i) => {
        nodes[i].neighbors = values.map((value) => nodes[value - 1]);
    });
    return nodes;
}

// The copy has to be connected the same way, without using any of the original nodes
function check(neighbors: number[][]) {
    const nodes = makeGraph(neighbors);
    const copy = cloneGraph(nodes[0] ?? null);
    if (nodes.length === 0) {
        assert.equal(copy, null);
        return;
    }

    assert.ok(copy, "Returned null");
    assert.equal(copy.val, 1);
    const found = new Map([[1, copy]]);
    const toCheck = [copy];
    for (const node of toCheck) {
        assert.ok(!nodes.includes(node), "Used an original node");
        assert.deepEqual(node.neighbors.map((neighbor) => neighbor.val), neighbors[node.val - 1]);
        for (const neighbor of node.neighbors) {
            if (!found.has(neighbor.val)) {
                found.set(neighbor.val, neighbor);
                toCheck.push(neighbor);
            }
            assert.ok(found.get(neighbor.val) === neighbor, "Copied the same node twice");
        }
    }
    assert.equal(found.size, nodes.length);
}

test("examples", () => {
    check([[2, 4], [1, 3], [2, 4], [1, 3]]);
    check([[]]); // One node with no neighbors
    check([]); // No nodes
});

test("edges", () => {
    check([[2], [1]]);
    check([[2, 3], [1, 3], [1, 2]]);
    check([[2], [1, 3], [2, 4], [3]]); // A line
});

test("more edges", () => {
    check([[2, 3, 4], [1], [1], [1]]); // All connected to the first one
});

test("biggest", () => {
    // 100 nodes in one big circle, the most LeetCode allows
    const node = Array.from({ length: 100 }, (_, i) => [(i + 99) % 100 + 1, (i + 1) % 100 + 1]);
    check(node);
});
