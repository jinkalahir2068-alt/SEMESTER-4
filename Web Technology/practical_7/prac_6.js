/*Write a program that creates a folder named my-data using fs.mkdir(). If the 
folder already exists, show an appropriate message. */
const fs = require("fs");

fs.mkdir("mydata", (err) => {
    if (err) {
        if (err.code === "EXIST") {
            console.error("Folder already exists");
        } else {
            console.error(err);
        }
    } else {
        console.log("Folder created successfully");
    }
});