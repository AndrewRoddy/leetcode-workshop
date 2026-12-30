import assert from "node:assert/strict";
import { test } from "node:test";
import { Bank } from "./main.ts";

test("examples", () => {
    const bank = new Bank([10, 100, 20, 50, 30]);
    assert.equal(bank.withdraw(3, 10), true);
    assert.equal(bank.transfer(5, 1, 20), true);
    assert.equal(bank.deposit(5, 20), true);
    assert.equal(bank.transfer(3, 4, 15), false);
    assert.equal(bank.withdraw(10, 50), false);
});

test("failed transfer changes nothing", () => {
    const bank = new Bank([5, 0]);
    assert.equal(bank.transfer(1, 3, 5), false);
    assert.equal(bank.withdraw(1, 5), true); // Still has all 5
    assert.equal(bank.withdraw(1, 1), false);
    assert.equal(bank.withdraw(1, 0), true);
});

test("huge amounts", () => {
    const bank = new Bank([1000000000000]);
    assert.equal(bank.deposit(1, 1000000000000), true);
    assert.equal(bank.withdraw(1, 2000000000000), true);
    assert.equal(bank.withdraw(1, 1), false);
});
