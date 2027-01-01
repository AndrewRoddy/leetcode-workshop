import assert from "node:assert/strict";
import { test } from "node:test";
import { UndergroundSystem } from "./main.ts";

// Decimals can be off by a tiny amount
function isClose(a: number, b: number): boolean {
    return Math.abs(a - b) < 1e-5;
}

test("examples", () => {
    const system = new UndergroundSystem();
    system.checkIn(45, "Leyton", 3);
    system.checkIn(32, "Paradise", 8);
    system.checkOut(45, "Waterloo", 15);
    system.checkOut(32, "Cambridge", 22);
    assert.ok(isClose(system.getAverageTime("Paradise", "Cambridge"), 14));
    system.checkIn(10, "Leyton", 24);
    system.checkOut(10, "Waterloo", 38);
    assert.ok(isClose(system.getAverageTime("Leyton", "Waterloo"), 13));
});

test("decimals", () => {
    const system = new UndergroundSystem();
    system.checkIn(1, "A", 1);
    system.checkOut(1, "B", 4);
    system.checkIn(1, "A", 5);
    system.checkOut(1, "B", 9);
    assert.ok(isClose(system.getAverageTime("A", "B"), 3.5));
    system.checkIn(2, "A", 10);
    system.checkOut(2, "B", 13);
    assert.ok(isClose(system.getAverageTime("A", "B"), 3.3333333333333335));
});

test("both directions", () => {
    const system = new UndergroundSystem();
    system.checkIn(1, "A", 1);
    system.checkOut(1, "B", 11);
    system.checkIn(1, "B", 20);
    system.checkOut(1, "A", 40);
    assert.ok(isClose(system.getAverageTime("A", "B"), 10));
    assert.ok(isClose(system.getAverageTime("B", "A"), 20));
});

test("similar names", () => {
    // Both pairs look the same when joined together
    const system = new UndergroundSystem();
    system.checkIn(1, "ab", 1);
    system.checkIn(2, "a", 1);
    system.checkOut(1, "c", 11);
    system.checkOut(2, "bc", 21);
    assert.ok(isClose(system.getAverageTime("ab", "c"), 10));
    assert.ok(isClose(system.getAverageTime("a", "bc"), 20));
});

test("many people", () => {
    // 5000 people who are all inside at the same time. Trips take 10001 to 15000
    const system = new UndergroundSystem();
    for (let i = 1; i <= 5000; i++) system.checkIn(i, "A", i);
    for (let i = 1; i <= 5000; i++) system.checkOut(i, "B", 10000 + 2 * i);
    assert.ok(isClose(system.getAverageTime("A", "B"), 12500.5));
});
