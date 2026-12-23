/*Create an EventEmitter instance, Register an event "greet" and print a message 
when triggered. Fire that event manually using .emit(). */
const EventEmitter = require('events');
const event = new EventEmitter();
event.on('greet', (name) => {
  console.log("Hello ", name);
});
event.emit('greet', "Jinkal");
