/*Write a program that checks if the file config.json exists in the current directory 
using fs.existsSync() and prints the result. */
const fs = require("fs");
const fileExists = fs.existsSync("source.txt");
console.log(`File exists: ${fileExists}`);