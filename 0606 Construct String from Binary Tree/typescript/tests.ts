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
