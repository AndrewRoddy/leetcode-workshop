export function canVisitAllRooms(rooms: number[][]): boolean {
    // code here
    return false;
}

// Skipped when tests.ts imports this file
if (process.argv[1] === import.meta.filename) {
    console.log(canVisitAllRooms([[1], [2], [3], []]));
}
