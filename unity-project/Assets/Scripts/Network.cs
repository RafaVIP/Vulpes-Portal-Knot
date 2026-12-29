using UnityEngine;
using UnityEngine.Networking;
using System.Runtime.InteropServices;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Scripting;

public partial class KnotGame : IPlayerInputSource, IGameStateReceiver
{
    [System.Serializable] class Config { public string signalingBaseUrl; }
    [System.Serializable] class Options { public bool host, resume; public string url, code; }
    [System.Serializable] class Message<T> { public int v=1; public string type; public uint tick; public T payload; }
    [System.Serializable] class Header { public int v; public string type; public uint tick; }
    readonly Queue<InputFrame> pending = new();
    GameState latest;
    bool host, online, waiting, saving, lost, direct, serverMode;
    string url="", code="", info="";
    float lastPacket, lastInput;
    uint sent, received;
    InputFrame previous;
    SavePoint restored;

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")] static extern int KnotInvitation();
    [DllImport("__Internal")] static extern void KnotDirect(int owner,int roster);
    [DllImport("__Internal")] static extern void KnotOpen(string json);
    [DllImport("__Internal")] static extern void KnotSend(string json);
    [DllImport("__Internal")] static extern void KnotClose();
    [DllImport("__Internal")] static extern void KnotSave(string json);
#else
    int KnotInvitation() => 0;
    void KnotDirect(int owner,int roster) => NetworkError("Red disponible en WebGL");
    void KnotOpen(string json) => NetworkError("Red disponible en WebGL");
    void KnotSend(string json) {}
    void KnotClose() {}
    void KnotSave(string json) {}
#endif

    IEnumerator LoadConfig()
    {
        string path = Application.streamingAssetsPath+"/net-config.json";
        if (!path.Contains("://")) path = new System.Uri(path).AbsoluteUri;
        using var req = UnityWebRequest.Get(path);
        yield return req.SendWebRequest();
        if (req.result == UnityWebRequest.Result.Success)
            url = JsonUtility.FromJson<Config>(req.downloadHandler.text).signalingBaseUrl;
        else info = req.error;
    }

    void OpenDirect(bool owner,bool resume=false)
    {
        multiplayer=direct=waiting=true;
        serverMode=solo=practice=singleMode=false;
        host=owner;
        restored=resume?localSave:null;
        info="";
        Application.runInBackground=true;
#if UNITY_WEBGL && !UNITY_EDITOR
        WebGLInput.captureAllKeyboardInput=false;
#endif
        KnotDirect(owner?1:0,restored?.snapshot.roster??selection);
    }

    static void RestoreKeys()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        WebGLInput.captureAllKeyboardInput=true;
#endif
    }

    [Preserve] public void DirectReady(string pair)
    {
        if(!direct || !waiting) return;
        if(!int.TryParse(pair,out int team) || team<0 || team>5) {
            KnotClose(); NetworkError("Dúo incompatible"); return;
        }
        selection=team;
        RestoreKeys();
        Connected(host?"Dúo  ·  P1":"Dúo  ·  P2");
    }

    void Open(bool owner, bool resume)
    {
        if (!System.Uri.TryCreate(url,System.UriKind.Absolute,out var uri) ||
            (uri.Scheme!="https" && (uri.Scheme!="http" || Application.absoluteURL.StartsWith("https:"))))
        { info="Revisa la URL de señalización"; return; }
        direct=false; waiting=true; host=owner; restored=null; info="Conectando…";
        KnotOpen(JsonUtility.ToJson(new Options{host=host,resume=resume,url=url,code=code}));
    }

    [Preserve] public void Room(string id) { code=id; info="Comparte el código "+id; }
    [Preserve] public void Backup(string json)
    {
        restored=SavePoint.Read(json);
        if (restored==null) { KnotClose(); NetworkError("Partida incompatible"); }
        else Store(restored);
    }
    [Preserve] public void Connected(string id)
    {
        code=id; solo=practice=false; online=true; waiting=false; info="";
        sent=received=0; previous=default; pending.Clear(); latest=null;
        lastPacket=Time.unscaledTime;
        Play(restored?.snapshot ?? new GameState{arches=arches,roster=selection});
    }
    [Preserve] public void NetworkError(string error)
    {
        RestoreKeys();
        if(online) KnotClose();
        info=error; waiting=false; lost=online; saving=false;
        if(!online) direct=false;
    }
    [Preserve] public void Saved(string id) { info="Guardado en "+id; Lobby(); }
    [Preserve] public void SaveFailed(string error) { info=error; saving=false; }
    [Preserve] public void Packet(string json)
    {
        if (!online || lost || json.Length>65536) return;
        try {
            var h=JsonUtility.FromJson<Header>(json);
            if (h==null || h.v!=1 || h.tick<=received) return;
            if (host) {
                if (h.type!="input" || pending.Count>=60) return;
                var input=JsonUtility.FromJson<Message<InputFrame>>(json).payload;
                if (input.playerId!=2 || input.tick!=h.tick || !(input.move.sqrMagnitude<=1.01f) || !(input.aim.sqrMagnitude<=1.01f)) return;
                pending.Enqueue(input);
            } else {
                if(h.type!="state") return;
                var frame=JsonUtility.FromJson<Message<GameState>>(json).payload;
                if(frame==null || frame.position?.Length!=2 || frame.velocity?.Length!=2 || frame.flash?.Length!=2 || frame.cooldown?.Length!=8 ||
                    frame.arts?.Length!=3 || System.Array.Exists(frame.arts,a=>a==null || a.owner<0 || a.owner>1) ||
                    frame.floorId?.Length!=2 || frame.offset?.Length!=2 || frame.nextLink<0 || frame.nextLink>1 ||
                    frame.roster<0 || frame.roster>5 || frame.phase<0 || frame.phase>6 || frame.levelId<1 || frame.levelId>10 ||
                    frame.arena && !Rules.HasArena(frame.levelId) || (frame.foes?.Length??0)!=RoomEnemyCount(frame) || frame.foes!=null && System.Array.Exists(frame.foes,f=>f==null) ||
                    frame.nodes<0 || frame.nodes>Rules.Mask(frame.levelId)) return;
                if(frame.missiles==null || frame.missiles.Count>256 ||
                   frame.missiles.Exists(m=>m==null || m.source<0 || m.source>=frame.foes.Length ||
                       frame.bonus>0 || (frame.arena
                           ? frame.levelId!=7 || m.kind!=15 || m.source==0
                           : m.kind is not (15 or 20 or 27) || AtlasPlan.Load(frame.levelId).creatures[m.source]!=m.kind))) return;
                if(frame.wounds?.Length!=3 || frame.chase?.team?.Length!=2 ||
                    frame.chase.fall?.Length!=32 || frame.chase.hunt?.Length!=LastPursuit.Foes.Length ||
                    frame.chase.alert?.Length!=LastPursuit.Foes.Length || frame.chase.facingRight?.Length!=LastPursuit.Foes.Length ||
                    System.Array.Exists(frame.chase.team,r=>r==null || r.hero<0 || r.hero>2) ||
                    System.Array.Exists(frame.position,p=>!(p.sqrMagnitude<1000000))) return;
                latest=frame;

            }
            received=h.tick; lastPacket=Time.unscaledTime;
        } catch(System.ArgumentException) { }
    }
    public bool TryRead(int id,uint tick,out InputFrame frame)
    {
        frame=default;
        if (!online || id==1) { frame=Read(id-1,id,tick); return true; }
        if(pending.Count>0) {
            previous=MergeInputs(pending);
            lastInput=Time.unscaledTime;
        } else if(Time.unscaledTime-lastInput>.15f) return false;
        frame=previous; frame.tick=tick; previous.pressed=0; return true;
    }

    // Keep the freshest axes while preserving short presses between simulation ticks.
    public static InputFrame MergeInputs(Queue<InputFrame> inputs)
    {
        var result=inputs.Dequeue();
        while(inputs.Count>0) {
            int buttons=result.pressed;
            result=inputs.Dequeue();
            result.pressed|=buttons;
        }
        return result;
    }

    public void Receive(GameState state)
    {
        KnotSend(JsonUtility.ToJson(new Message<GameState>{type="state",tick=++sent,payload=state}));
    }
    void GuestStep()
    {
        var input=Read(0,2,++sent);
        KnotSend(JsonUtility.ToJson(new Message<InputFrame>{type="input",tick=sent,payload=input}));
        if(latest!=null) {
            var next=latest; latest=null;
            if(next.transition==1 && s.transition!=1 || next.campaignComplete && !s.campaignComplete) RestorePage(next.levelId);
            if(next.levelId!=s.levelId || next.arena!=s.arena || (next.bonus>0)!=(s.bonus>0)) Build(next);
            s=next;
        }
        for(int i=0;i<2;i++) {
            bodies[i].linearVelocity=Vector2.zero;
            bodies[i].position=Vector2.Lerp(bodies[i].position,s.position[i],.5f);
        }
    }
}
