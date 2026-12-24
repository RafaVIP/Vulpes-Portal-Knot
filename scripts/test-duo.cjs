// Contract tests for the WebGL invitation UI. No network or real SDP is used here.
const vm=require("node:vm"), fs=require("node:fs"), assert=require("node:assert/strict");
const source=fs.readFileSync("unity-project/Assets/Plugins/WebGL/WebRtcBridge.jslib","utf8");
const base="https://example.org/Knot/?rev=1";
const settle=()=>new Promise(resolve=>setImmediate(resolve));
function client(href,build="test1") {
  const elements=[], events=[], lib={}, Module={canvas:{focus(){}}};
  const location=new URL(href);
  function createElement(tag) {
    const el={tag,style:{},value:"",isConnected:true,appendChild(){},setAttribute(){},select(){},
      addEventListener(){},showModal(){},close(){},remove(){this.isConnected=false;},
      cloneNode(){return createElement(tag);}};
    elements.push(el);
    return el;
  }
  class Peer {
    constructor(){this.iceGatheringState="complete";}
    createDataChannel(label){return {label};}
    createOffer(){return {type:"offer",sdp:"v=0\r\nm=application 9 UDP/DTLS/SCTP webrtc-datachannel\r\na=candidate:fake\r\n"};}
    createAnswer(){return {...this.createOffer(),type:"answer"};}
    setLocalDescription(desc){this.localDescription=desc;}
    setRemoteDescription(desc){this.remoteDescription=desc;}
    close(){}
  }
  vm.runInNewContext(source,{Module,location,URL,TextEncoder,TextDecoder,btoa,atob,crypto,
    SendMessage:(...args)=>events.push(args),document:{createElement,body:createElement("body"),querySelector:()=>({content:build})},
    history:{replaceState(){}},window:{RTCPeerConnection:Peer},RTCPeerConnection:Peer,
    setTimeout:()=>1,clearTimeout(){},LibraryManager:{library:lib},mergeInto:Object.assign});
  return {events,lib,Module,button:async label=>{elements.find(e=>e.textContent===label).onclick();await settle();},
    get output(){return elements.filter(e=>e.tag==="textarea")[0].value;},
    set input(value){elements.filter(e=>e.tag==="textarea")[1].value=value;},
    has:text=>elements.some(e=>e.textContent?.includes(text))};
}
(async()=>{
  const host=client(base);
  host.lib.KnotDirect(1,4);await settle();
  assert.ok(host.output.startsWith(base+"#duo="));
  const guest=client(host.output);
  assert.equal(guest.lib.KnotInvitation(),1);
  guest.lib.KnotDirect(0,0);
  await guest.button("Aceptar invitación");
  assert.ok(guest.output.startsWith(base+"#respuesta="));
  const stale=client(host.output,"test2");
  stale.lib.KnotDirect(0,0);
  await stale.button("Aceptar invitación");
  assert.ok(stale.has("Versiones distintas"));
  const other=client(base);
  other.lib.KnotDirect(1,4);await settle();
  other.input=guest.output;await other.button("Conectar");
  assert.ok(other.has("otra partida"));
  host.input=host.output;await host.button("Conectar");
  assert.ok(host.has("respuesta válido"));
  host.input=guest.output;await host.button("Conectar");
  host.Module.knot.channel.onopen();
  assert.deepEqual(host.events,[["Knot","DirectReady","4"]]);
  host.lib.KnotClose();
  assert.equal(host.Module.knot,null);
  console.log("OK: invitación, respuesta, rol, versión, sesión, cierre");
})().catch(error=>{console.error(error);process.exitCode=1;});
