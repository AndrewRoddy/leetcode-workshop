import assert from "node:assert/strict";
import { test } from "node:test";
import { tree2str } from "./main.ts";
import { makeTree } from "./tree.ts";

test("examples", () => {
    assert.equal(tree2str(makeTree([1, 2, 3, 4])), "1(2(4))(3)");
    assert.equal(tree2str(makeTree([1, 2, 3, null, 4])), "1(2()(4))(3)");
});

test("edges", () => {
    assert.equal(tree2str(makeTree([5])), "5");
    assert.equal(tree2str(makeTree([-1, null, -2])), "-1()(-2)");
    assert.equal(tree2str(makeTree([1, 2])), "1(2)");
});

test("more edges", () => {
    assert.equal(tree2str(makeTree([0, null, 0])), "0()(0)"); // A 0 still counts as a node
    assert.equal(tree2str(makeTree([1, 2, 3, 4, 5, 6, 7])), "1(2(4)(5))(3(6)(7))");
});

test("long chain", () => {
    const values: (number | null)[] = [0];
    for (let i = 1; i < 1000; i++) values.push(0, null);
    const expected = "0(".repeat(999) + "0" + ")".repeat(999);
    assert.equal(tree2str(makeTree(values)), expected);
});
