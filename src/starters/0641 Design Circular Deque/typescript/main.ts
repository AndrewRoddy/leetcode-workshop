export class MyCircularDeque {
    constructor(k: number) {
        // code here
    }

    insertFront(value: number): boolean {
        // code here
        return false;
    }

    insertLast(value: number): boolean {
        // code here
        return false;
    }

    deleteFront(): boolean {
        // code here
        return false;
    }

    deleteLast(): boolean {
        // code here
        return false;
    }

    getFront(): number {
        // code here
        return 0;
    }

    getRear(): number {
        // code here
        return 0;
    }

    isEmpty(): boolean {
        // code here
        return false;
    }

    isFull(): boolean {
        // code here
        return false;
    }
}

// Skipped when tests.ts imports this file
if (process.argv[1] === import.meta.filename) {
    const deque = new MyCircularDeque(3);
    console.log(deque.insertLast(1));
    console.log(deque.insertLast(2));
    console.log(deque.insertFront(3));
    console.log(deque.insertFront(4));
    console.log(deque.getRear());
    console.log(deque.isFull());
    console.log(deque.deleteLast());
    console.log(deque.insertFront(4));
    console.log(deque.getFront());
}
