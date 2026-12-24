mergeInto(LibraryManager.library, {
  // Browser-native controls preserve paste, selection and the user gesture for clipboard writes.
  KnotInvitation: function () {
    return /^#(duo|respuesta)=/.test(location.hash) ? 1 : 0;
  },
  KnotDirect: function (owner, roster) {
    if (Module.knot) Module.knot.close();
    var pc, timer, live=false, closed=false, id, current, generated="";
    var revision=document.querySelector('meta[name="knot-build"]');
    var build=revision ? revision.content : "local-1";
    var address=new URL(location.href), incoming=address.hash;
    address.hash="";
    var panel=document.createElement("dialog");
    panel.style.cssText="color:#fff3df;background:#151328;border:1px solid #8874aa;border-radius:22px;padding:24px;width:min(410px,78vw);max-height:82vh;box-shadow:0 15px 85px #040211bf;font:15px/1.4 system-ui";
    function element(tag,text,style) {
      var node=document.createElement(tag);
      node.textContent=text;
      node.style.cssText=style||"";
      panel.appendChild(node);
      return node;
    }
    function button(label,action,primary) {
      var b=element("button",label,"cursor:pointer;font:600 14px system-ui;margin:10px 8px 0 0;padding:11px 17px;border:0;border-radius:12px;background:"+(primary?"#ffdb97;color:#19152b":"#373052;color:#fff3df"));
      b.type="button";
      b.onclick=function(){ Promise.resolve().then(action).catch(fail); };
      return b;
    }
    element("div","V U L P E S   /   D Ú O   ·   WEBRTC","color:#aaf6ea;font-size:11px;letter-spacing:1px");
    var title=element("h2",owner?"Invita a tu compañero":"Invitación a jugar","font:27px Georgia;margin:10px 0;color:#ffdb97");
    var steps=element("p","","margin:8px 0 14px");
    var out=element("textarea","","display:none;width:100%;box-sizing:border-box;background:#0c0a1d;border:1px solid #73658d;color:#c0b6da;border-radius:9px;padding:9px;resize:none");
    out.readOnly=true;
    out.setAttribute("aria-label","Enlace para compartir");
    out.onclick=function(){out.select();};
    var copy=button(owner?"Copiar invitación":"Copiar respuesta",async function(){
      out.select();
      try { await navigator.clipboard.writeText(generated); status.textContent="Enlace copiado."; }
      catch(e) { status.textContent="Usa Ctrl+C para copiar el enlace seleccionado."; }
    },true);
    copy.hidden=true;
    var input=out.cloneNode(false);
    input.readOnly=false;
    input.maxLength=24576;
    input.placeholder=owner?"Pega aquí el enlace de respuesta":"Pega aquí la invitación";
    input.setAttribute("aria-label",input.placeholder);
    input.style.marginTop="14px";
    panel.appendChild(input);
    var next=button(owner?"Conectar":"Aceptar invitación",proceed,true);
    var cancel=button("Cancelar",function(){fail("Invitación cancelada");},false);
    var status=element("div","","margin-top:12px;color:#aaf6ea");
    element("small","Comparte los enlaces solo con tu compañero. Incluyen datos de conexión de tu red. Mantén esta pestaña abierta.","display:block;margin-top:10px;color:#b9adcf");
    panel.addEventListener("cancel",function(e){e.preventDefault();fail("Invitación cancelada");});
    ["keydown","keypress","keyup"].forEach(function(name){ panel.addEventListener(name,function(e){e.stopPropagation();}); });
    (document.fullscreenElement && document.fullscreenElement.tagName!=="CANVAS" ? document.fullscreenElement : document.body).appendChild(panel);
    panel.showModal();
    function dismiss() {
      clearTimeout(timer);
      if(panel.isConnected) { panel.close(); panel.remove(); Module.canvas.focus(); }
    }
    function close() {
      if(closed) return;
      closed=true; dismiss();
      if(pc) pc.close();
    }
    function fail(reason) {
      if(closed) return;
      close();
      SendMessage("Knot","NetworkError",typeof reason==="string"?reason:"No se pudo conectar. Crea otra invitación.");
    }
    var api=Module.knot={close:close};
    function waitForPeer(ms) {
      clearTimeout(timer);
      timer=setTimeout(function(){fail("Sin conexión directa. Prueba otra red y una invitación nueva.");},ms);
    }
    // No signaling endpoint. Put the complete ICE description in the fragment, never the query string.
    // Version 2 dictionary. JSON escapes control characters, so every token is unambiguous.
    // Preserve all candidates, credentials and unknown SDP attributes byte for byte.
    var tokens=[
      "v=0\\r\\no=- ", " 2 IN IP4 127.0.0.1\\r\\ns=-\\r\\nt=0 0\\r\\n",
      "a=group:BUNDLE 0\\r\\na=extmap-allow-mixed\\r\\n",
      "a=msid-semantic: WMS", "m=application ", " UDP/DTLS/SCTP webrtc-datachannel\\r\\nc=IN IP4 ",
      "\\r\\na=candidate:", " 1 udp ", " typ host generation 0 ufrag ",
      " typ srflx raddr 0.0.0.0 rport 0 generation 0 ufrag ", " network-cost ",
      "\\r\\na=ice-ufrag:", "\\r\\na=ice-pwd:", "\\r\\na=ice-options:trickle",
      "\\r\\na=fingerprint:sha-256 ", "\\r\\na=setup:", "\\r\\na=mid:0",
      "\\r\\na=sctp-port:5000\\r\\na=max-message-size:262144\\r\\n",
      "\\r\\n", ".local ", " network-id ", " generation 0 ", " typ srflx ",
      '{"v":1,"build":"', '","id":"', '","roster":', ',"type":"offer","sdp":"', ',"type":"answer","sdp":"'
    ];
    function link(desc) {
      var payload=JSON.stringify({v:1,build:build,id:id,roster:roster,type:desc.type,sdp:desc.sdp});
      tokens.forEach(function(token,i){payload=payload.split(token).join(String.fromCharCode(i+1));});
      var data=btoa(String.fromCharCode.apply(null,new TextEncoder().encode(payload)));
      return address.origin+address.pathname+(owner?"#duo=2.":"#respuesta=2.")+data.replace(/\+/g,"-").replace(/\//g,"_").replace(/=+$/,"");
    }
    function read(value) {
      var u=new URL(value.trim());
      var prefix=owner?"#respuesta=":"#duo=";
      if(u.origin!==address.origin || u.pathname!==address.pathname || !u.hash.startsWith(prefix) || u.hash.length>24576) throw Error();
      var encoded=u.hash.slice(prefix.length), packed=encoded.startsWith("2.");
      var raw=atob(encoded.slice(packed?2:0).replace(/-/g,"+").replace(/_/g,"/"));
      var payload=new TextDecoder().decode(Uint8Array.from(raw,function(c){return c.charCodeAt(0);}));
      if(packed) payload=payload.replace(/[\x01-\x1c]/g,function(c){return tokens[c.charCodeAt(0)-1];});
      if(payload.length>24576) throw Error();
      var data=JSON.parse(payload);
      if(data.v!==1 || data.type!==(owner?"answer":"offer") || !/^[a-f0-9]{32}$/.test(data.id) ||
         !Number.isInteger(data.roster) || data.roster<0 || data.roster>5 ||
         typeof data.sdp!=="string" || !/^v=0/.test(data.sdp) || !/^m=application /m.test(data.sdp) ||
         /^m=(?!application )/m.test(data.sdp)) throw Error();
      return data;
    }
    function wire(channel) {
      if(api.channel || channel.label!=="knot-1") {channel.close();return;}
      api.channel=channel;
      channel.onopen=function(){
        if(closed) return;
        live=true; dismiss();
        SendMessage("Knot","DirectReady",String(roster));
      };
      channel.onmessage=function(e){
        if(live && !closed && typeof e.data==="string" && e.data.length<=65536) SendMessage("Knot","Packet",e.data);
      };
      channel.onclose=function(){fail("Tu compañero se desconectó.");};
      channel.onerror=function(){fail("Se interrumpió la conexión directa.");};
    }
    async function gather() {
      if(pc.iceGatheringState!=="complete") await new Promise(function(resolve){
        var limit=setTimeout(resolve,12000);
        pc.onicegatheringstatechange=function(){if(pc.iceGatheringState==="complete"){clearTimeout(limit);resolve();}};
      });
      if(closed || live) return;
      if(!/^a=candidate:/m.test(pc.localDescription.sdp)) {fail("La red no permite obtener candidatos WebRTC.");return;}
      generated=link(pc.localDescription);
      out.value=generated; out.style.display="block"; copy.hidden=false;
      status.textContent=/ typ (srflx|relay) /m.test(pc.localDescription.sdp)?"":"Solo se detectaron rutas locales. Si están en redes distintas, prueben otra red.";
      if(owner) {
        steps.textContent="1. Envía la invitación.  2. Pega la respuesta de tu compañero abajo y pulsa Conectar.";
        input.style.display="block"; next.hidden=false;
      } else {
        title.textContent="Devuelve tu respuesta";
        steps.textContent="Devuelve este enlace ahora. P1 debe pegarlo en la pestaña original y pulsar Conectar antes de que venza la negociación.";
      }
      waitForPeer(600000);
    }
    function start(){
      pc=new RTCPeerConnection({iceServers:[{urls:["stun:stun.l.google.com:19302","stun:stun1.l.google.com:19302"]}]});
      pc.onconnectionstatechange=function(){
        if(pc.connectionState!=="failed") return;
        if(live) fail("Se perdió la conexión con tu compañero.");
        else if(!owner) fail("No llegó la conexión de P1. Repitan el intercambio sin demora.");
        else fail("Sin ruta directa. Prueben otra red y creen una invitación nueva.");
      };
    }
    async function proceed() {
      var data;
      try {data=read(input.value);} catch(e){status.textContent=owner?"Pega un enlace de respuesta válido. Copia el enlace completo, incluido #respuesta=.":"Invitación no válida. Copia el enlace completo, incluido #duo=.";return;}
      if(data.build!==build){status.textContent="Versiones distintas. Recarguen el juego y creen otra invitación.";return;}
      if(owner && (data.id!==id || data.roster!==roster)){status.textContent="La respuesta pertenece a otra partida.";return;}
      next.hidden=true;
      status.textContent=owner?"Conectando…":"Preparando respuesta…";
      if(!owner) {
        start(); id=data.id; roster=data.roster;
        pc.ondatachannel=function(e){wire(e.channel);};
      }
      await pc.setRemoteDescription({type:data.type,sdp:data.sdp});
      if(closed || live) return;
      input.style.display="none";
      if(owner) waitForPeer(30000);
      else { await pc.setLocalDescription(await pc.createAnswer()); await gather(); }
    }
    async function begin(){
      if(!window.RTCPeerConnection) {fail("Usa un navegador con WebRTC.");return;}
      if(owner) {
        next.hidden=true;
        steps.textContent="Preparando tu enlace privado…";
        start();
        id=Array.from(crypto.getRandomValues(new Uint8Array(16)),function(b){return b.toString(16).padStart(2,"0");}).join("");
        wire(pc.createDataChannel("knot-1"));
        await pc.setLocalDescription(await pc.createOffer());
        await gather();
      } else if(incoming.startsWith("#respuesta=")) {
        generated=location.href;
        title.textContent="Vuelve a la pestaña original";
        steps.textContent="Copia esta respuesta y pégala donde creaste la invitación.";
        out.value=generated; out.style.display="block"; copy.hidden=false;next.hidden=true;
        history.replaceState(null,"",address.href);
      } else {
        steps.textContent="Jugarás como P2. Acepta solo si conoces al anfitrión. Después tendrás que devolverle un enlace.";
        if(incoming.startsWith("#duo=")) {
          input.value=location.href;
          history.replaceState(null,"",address.href);
        } else input.style.display="block";
      }
    }
    begin().catch(fail);
  },
  KnotOpen: function (ptr) {
    var cfg = JSON.parse(UTF8ToString(ptr));
    if (Module.knot) Module.knot.close();
    var host = cfg.host, code = cfg.code.trim().toUpperCase();
    var pc = new RTCPeerConnection({iceServers:[{urls:"stun:stun.l.google.com:19302"}]});
    var stop = new AbortController(), live = false, publishing = false;
    var local = [], seen = new Set(), root = cfg.url.replace(/\/$/,"")+"/rooms";
    function notify(name, data) {
      if (!stop.signal.aborted) SendMessage("Knot", name, data);
    }
    function close() { stop.abort(); pc.close(); }
    function fail(err) { notify("NetworkError", String(err)); close(); }
    async function request(path, body) {
      var response = await fetch(root+path, {
        method: body === undefined ? "GET" : "POST",
        headers: body ? {"Content-Type":"application/json"} : {},
        body: body ? JSON.stringify(body) : undefined, signal:stop.signal
      });
      if (!response.ok) throw Error("HTTP "+response.status);
      return response.json();
    }
    var api = Module.knot = {close: close, save: async function (save) {
      var result = await request("/"+code+"/save",{save:save});
      if (result.status !== "saved") throw Error("Guardado sin confirmar");
      notify("Saved",code);
      close();
    }};
    function wire(ch) {
      api.channel = ch;
      ch.onopen = function () { live=true; notify("Connected",code); };
      ch.onmessage = function (event) { notify("Packet",event.data); };
      ch.onclose = function () { if (live) notify("NetworkError","Canal cerrado"); else fail("Canal cerrado"); };
    }
    async function flush() {
      if (publishing && local.length && !live)
        await request("/"+code+"/ice",{role:host?"host":"guest",ice:local.splice(0)});
    }
    pc.onicecandidate = function (ev) {
      if (ev.candidate) { local.push(ev.candidate.toJSON()); flush().catch(fail); }
    };
    async function run() {
      if ((!host || cfg.resume) && !/^[23456789ABCDEFGHJKLMNPQRSTUVWXYZ]{6}$/.test(code))
        throw Error("Código inválido");
      if (host) {
        wire(pc.createDataChannel("knot"));
        await pc.setLocalDescription(await pc.createOffer());
        if (cfg.resume) {
          var path = "/"+code;
          var old = await request(path);
          if (old.status !== "saved" || !old.save || !old.save.snapshot) throw Error("Se requiere una sala guardada");
          var progress = old.save;
          delete progress.session;
          notify("Backup",JSON.stringify(progress));
          var id = Array.from(crypto.getRandomValues(new Uint32Array(4))).join("-");
          try {
            var first = await request(path+"/resume",null);
            if (JSON.stringify(first.save.snapshot)!==JSON.stringify(progress.snapshot)) throw Error("Progreso distinto");
            var temp = Object.assign({},progress,{session:{id:id,offer:pc.localDescription}});
            await request(path+"/save",{save:temp});
            await request(path+"/resume",null);
            var check = await request(path);
            if (check.status!=="active" || check.save.session.id!==id ||
                JSON.stringify(check.save.snapshot)!==JSON.stringify(progress.snapshot)) throw Error("Sesión incompatible");
          } catch (e) {
            var current = await request(path);
            if (current.status === "active") await request(path+"/save",{save:progress});
            throw e;
          }
        } else {
          code = (await request("",{offer:pc.localDescription,ice:local.splice(0)})).code;
        }
        notify("Room",code);
      } else {
        pc.ondatachannel = function (ev) { wire(ev.channel); };
        var room = await request("/"+code);
        if (room.status!=="active") throw Error("Espera al anfitrión");
        var session = room.save && room.save.session;
        if (cfg.resume && !session) throw Error("Falta oferta nueva");
        await pc.setRemoteDescription(session ? session.offer : room.offer);
        await pc.setLocalDescription(await pc.createAnswer());
        await request("/"+code+"/answer",{answer:pc.localDescription,ice:local.splice(0)});
      }
      publishing=true;
      await flush();
      while (!live && !stop.signal.aborted) {
        var remote = await request("/"+code+(host?"/answer":""));
        if (live) break;
        if (host && !pc.remoteDescription && remote.status==="ready") await pc.setRemoteDescription(remote.answer);
        if (pc.remoteDescription) for (var candidate of remote.ice || []) {
          var key = JSON.stringify(candidate);
          if (!seen.has(key)) { await pc.addIceCandidate(candidate); seen.add(key); }
        }
        await new Promise(function (resolve) { setTimeout(resolve,400); });
      }
    }
    run().catch(fail);
  },
  KnotSend: function (ptr) {
    var ch = Module.knot && Module.knot.channel;
    if (ch && ch.readyState==="open" && ch.bufferedAmount<131072) ch.send(UTF8ToString(ptr));
  },
  KnotSave: function (ptr) {
    Module.knot.save(JSON.parse(UTF8ToString(ptr))).catch(function(e){ SendMessage("Knot","SaveFailed",String(e)); });
  },
  KnotClose: function () { if (Module.knot) Module.knot.close(); Module.knot=null; }
});
