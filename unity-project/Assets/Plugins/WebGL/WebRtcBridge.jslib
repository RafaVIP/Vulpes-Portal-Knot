mergeInto(LibraryManager.library, {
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
    var ch = Module.knot.channel;
    if (ch && ch.readyState==="open") ch.send(UTF8ToString(ptr));
  },
  KnotSave: function (ptr) {
    Module.knot.save(JSON.parse(UTF8ToString(ptr))).catch(function(e){ SendMessage("Knot","SaveFailed",String(e)); });
  },
  KnotClose: function () { if (Module.knot) Module.knot.close(); }
});
