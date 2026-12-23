/* Create a new URL object with base, then append pathname and query, also print 
the final URL. */
const myurl = new URL("https://internship.aicte-india.org/internships?loc=Rajkot");
myurl.pathname = "/internships";
myurl.searchParams.append("type", "internship");
console.log("Final URL:", myurl.href);