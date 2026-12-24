var student={
    name:"jinkal",
    age:18,
    semester:5
}
for (i in student){
    console.log(student[i]);
}
arr=["jinkal","jaimin","magnolia"];
for (i of arr){
    console.log(i);
}
number=[10,20,30,40,50];
number.forEach(function(value,index){
    console.log(value*2);
})
number.map(function(value,index){
    console.log(value*2);
})