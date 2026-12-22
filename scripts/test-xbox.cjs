const vm=require("node:vm"), assert=require("node:assert/strict"), fs=require("node:fs");
const pads=[], memory=new Float32Array(8), lib={};
vm.runInNewContext(fs.readFileSync("unity-project/Assets/Plugins/WebGL/Pad.jslib","utf8"),{
  navigator:{getGamepads:()=>pads}, Module:{}, HEAPF32:memory,
  LibraryManager:{library:lib}, mergeInto:Object.assign
});
const read=i=>lib.KnotPad(i,4*i*4);
const pad=()=>({connected:true,axes:[.5,-1,-.25,1],buttons:Array.from({length:17},()=>({pressed:false,value:0}))});
assert.equal(read(0),-1);
pads[2]=pad();
for(let i=0;i<16;i++){
  pads[2].buttons[i].pressed=true;
  assert.equal(read(0),1<<i);
  pads[2].buttons[i].pressed=false;
}
assert.deepEqual(Array.from(memory.slice(0,4)),pads[2].axes);
pads[0]=pad();
pads[0].buttons[7].value=.51;
assert.equal(read(1),128);
pads[2]=null;
assert.equal(read(0),-1);
assert.equal(read(1),128);
pads[3]=pad(); pads[3].buttons[0].pressed=true;
assert.equal(read(0),1);
assert.equal(read(1),128);
console.log("Xbox WebGL OK");
