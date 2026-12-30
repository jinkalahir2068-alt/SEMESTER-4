const fs = require("fs");
const data = "do you see the magic";
fs.appendFile("prac_1.txt",data,(err)=>{
    if(err){
        console.error(err);
        return;
    }else{
        console.log("data appended successfully");
    }
    
})