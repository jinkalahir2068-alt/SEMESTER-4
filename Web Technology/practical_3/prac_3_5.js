const numbers= [10,20,30];
const a=[...numbers];
const c=[...numbers,...a];
console.log(...numbers);
console.log(...a);
console.log(...c);