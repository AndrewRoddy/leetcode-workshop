import assert from "node:assert/strict";
import { test } from "node:test";
import { printVertically } from "./main.ts";

test("examples", () => {
    assert.deepEqual(printVertically("HOW ARE YOU"), ["HAY", "ORO", "WEU"]);
    assert.deepEqual(printVertically("TO BE OR NOT TO BE"), ["TBONTB", "OEROOE", "   T"]);
    assert.deepEqual(printVertically("CONTEST IS COMING"), ["CIC", "OSO", "N M", "T I", "E N", "S G", "T"]);
});

test("edges", () => {
    assert.deepEqual(printVertically("A"), ["A"]);
    assert.deepEqual(printVertically("HELLO"), ["H", "E", "L", "L", "O"]);
    assert.deepEqual(printVertically("A BC DEF"), ["ABD", " CE", "  F"]);
});
