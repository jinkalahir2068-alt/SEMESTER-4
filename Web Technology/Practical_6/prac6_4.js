const url = require("url");
const myurl = new URL("https://internship.aicte-india.org/internships?loc=Rajkot");
console.log("protocol:", myurl.protocol);
console.log("host:", myurl.host);
console.log("hostname:", myurl.hostname);
console.log("search:", myurl.search);