const fs = require("fs");
fs.unlink("prac_1.txt",(err)=>{
    if(err){
        console.error(err); 
    }else{
        console.log("file deleted successfully");
    }
})