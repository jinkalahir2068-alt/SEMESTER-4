const fs = require("fs");
const data = "Hello Do you see the magic";
fs.writeFile("prac_1.txt",data,(err)=>{
    if(err){
        console.error(err);
        return;
    }else{
        console.log("data written successfully");
    }
    
})