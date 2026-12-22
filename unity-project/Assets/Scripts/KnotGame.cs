using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public partial class KnotGame : MonoBehaviour
{
    public Tuning tuning;
    GameState s, exterior;
    SavePoint safe;
    bool playing, arches;
    Camera view;
    readonly int[] edges = new int[2];
    readonly int[] down = new int[2];
    readonly Vector2[] move = new Vector2[2];
    readonly Key[][] keys = {
        new[]{Key.Digit1,Key.Digit2,Key.Digit3,Key.Digit4,Key.Space,Key.Enter},
        new[]{Key.H,Key.J,Key.K,Key.L,Key.F,Key.G}
    };
    void Awake()
    {
        DontDestroyOnLoad(gameObject);
        view=gameObject.AddComponent<Camera>();
        view.orthographic=true; view.orthographicSize=6;
        view.clearFlags=CameraClearFlags.SolidColor;
        view.backgroundColor=new Color(.055f,.043f,.14f);
        transform.position=new Vector3(0,0,-10);
        Time.fixedDeltaTime=1f/60;
        Physics2D.gravity=Vector2.down*tuning.gravity;
        StartCoroutine(LoadConfig());
        Lobby();
    }
    void Lobby()
    {
        Time.timeScale=1;
        KnotClose();
        playing=online=waiting=saving=lost=false;
        if(world) Destroy(world);
        SceneManager.LoadScene("01_Lobby");
    }
    void Play(GameState start)
    {
        playing=true; safe=new SavePoint(start);
        SceneManager.LoadScene("02_Game");
        Build(start.Copy());
    }
    void Store(SavePoint point)
    {
        PlayerPrefs.SetString("knot.v1",JsonUtility.ToJson(point)); PlayerPrefs.Save();
    }
    void Save()
    {
        Store(safe);
        if(online && host) { saving=true; KnotSave(JsonUtility.ToJson(safe)); }
        else Lobby();
    }
    void Update()
    {
        if(!playing) return;
        if(online && !saving && !lost && Time.unscaledTime-lastPacket>2) NetworkError("Sin conexión");
        for(int i=0;i<2;i++) {
            var k=Keyboard.current;
            int mask=0;
            Vector2 axis=default;
            if(k!=null) {
                for(int j=0;j<6;j++) if(k[keys[i][j]].isPressed) mask|=1<<j;
                axis=i==0 ? new Vector2(k.rightArrowKey.ReadValue()-k.leftArrowKey.ReadValue(), k.upArrowKey.ReadValue()-k.downArrowKey.ReadValue())
                    : new Vector2(k.dKey.ReadValue()-k.aKey.ReadValue(),k.wKey.ReadValue()-k.sKey.ReadValue());
            }
            if(Gamepad.all.Count>i) {
                var p=Gamepad.all[i];
                if(p.leftStick.ReadValue().magnitude>tuning.deadZone) axis=p.leftStick.ReadValue();
                mask|=(p.buttonSouth.isPressed?1:0)|(p.buttonEast.isPressed?2:0)|(p.buttonNorth.isPressed?4:0)|
                    (p.buttonWest.isPressed?8:0)|(p.rightShoulder.isPressed?16:0)|(p.leftShoulder.isPressed?32:0);
            }
            move[i]=Vector2.ClampMagnitude(axis,1);
            edges[i]|=mask & ~down[i]; down[i]=mask;
        }
    }
    InputFrame Read(int i,int id,uint tick)
    {
        var result=new InputFrame{tick=tick,playerId=id,move=move[i],aim=move[i],pressed=edges[i],held=down[i]};
        edges[i]=0; return result;
    }
    void FixedUpdate()
    {
        if(!playing || saving || lost) return;
        if(online && !host) { GuestStep(); return; }
        if(!s.campaignComplete) Simulate();
        s.tick++;
        if(online && s.tick%3==0) Receive(s.Copy());
    }
    void OnGUI()
    {
        GUI.matrix=Matrix4x4.Scale(Vector3.one*Mathf.Min(Screen.width/900f,Screen.height/540f));
        if(!playing) {
            GUILayout.BeginArea(new Rect(225,52,450,460),GUI.skin.box);
            GUILayout.Space(16);
            GUILayout.Label("<size=28><b>VULPES   /   KNOT</b></size>");
            GUILayout.Label("P1   Flechas · Espacio · 1–4 · Intro\nP2   WASD · F · H J K L · G\nSalta, reúne los rombos y llega junto a tu pareja al portal.");
            if(!waiting) {
                arches=GUILayout.Toggle(arches,"Reaparecer en arcos desde N3");
                if(GUILayout.Button("Jugar en pareja local",GUILayout.Height(36))) Play(new GameState{arches=arches});
                var saved=SavePoint.Read(PlayerPrefs.GetString("knot.v1"));
                if(saved!=null && GUILayout.Button("Continuar local   ·   N"+saved.snapshot.levelId)) Play(saved.snapshot);
                GUILayout.Space(12);
                GUILayout.Label("WebGL   /   Servidor y código de sala");
                url=GUILayout.TextField(url);
                code=GUILayout.TextField(code,6);
                GUILayout.BeginHorizontal();
                if(GUILayout.Button("Crear")) Open(true,false);
                if(GUILayout.Button("Unirse")) Open(false,false);
                if(GUILayout.Button("Reabrir")) Open(true,true);
                if(GUILayout.Button("Continuar invitado")) Open(false,true);
                GUILayout.EndHorizontal();
            } else if(GUILayout.Button("Cancelar")) { KnotClose(); waiting=false; info=""; }
            GUILayout.Label(info);
            GUILayout.EndArea();
            return;
        }
        GUI.Box(new Rect(10,8,680,64),$"N{s.levelId}  ·  {titles[s.levelId-1]}    |    Hilo {s.integrity:0}% {(s.shield?"◆":"")}    |    Nodos {Count(s.nodes)}/{Count(Rules.Mask(s.levelId))}    |    {code}\n"+Hint()+"\n"+info);
        if((!online || host) && !saving && GUI.Button(new Rect(700,8,190,30),"Guardar y salir · "+(safe.snapshot.checkpoint?"arco":"inicio"))) Save();
        if(GUI.Button(new Rect(700,42,190,28),"Volver sin guardar")) Lobby();
    }
}
