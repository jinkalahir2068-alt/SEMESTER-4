/*Write a program that uses child_process.spawn() to run the command to print 
files and folders of current directory.*/
const { spawn } = require('child_process');
const child = spawn('cmd', ['/c', 'dir']);

child.stdout.on('data', (data) => {
  console.log(data.toString());
});

child.stderr.on('data', (data) => {
  console.log("error",data.toString());
});

child.on('close', (code) => {
  console.log(`terminated ${code}`);
}
)

