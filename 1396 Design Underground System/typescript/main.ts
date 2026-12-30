export class UndergroundSystem {
    constructor() {
        // code here
    }

    checkIn(id: number, stationName: string, t: number): void {
        // code here
    }

    checkOut(id: number, stationName: string, t: number): void {
        // code here
    }

    getAverageTime(startStation: string, endStation: string): number {
        // code here
        return 0;
    }
}

// Skipped when tests.ts imports this file
if (process.argv[1] === import.meta.filename) {
    const system = new UndergroundSystem();
    system.checkIn(45, "Leyton", 3);
    system.checkIn(32, "Paradise", 8);
    system.checkOut(45, "Waterloo", 15);
    system.checkOut(32, "Cambridge", 22);
    console.log(system.getAverageTime("Paradise", "Cambridge"));
    system.checkIn(10, "Leyton", 24);
    system.checkOut(10, "Waterloo", 38);
    console.log(system.getAverageTime("Leyton", "Waterloo"));
}
