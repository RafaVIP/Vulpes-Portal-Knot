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
        InitArt(); RiftArt(); LoadMonsters();
        CreateLedges();
        InitInterface();
        LoadPoses();
        StartCoroutine(LoadConfig());
        Lobby();
    }
    void Lobby()
    {
        Time.timeScale=1;
        KnotClose();
        localSave=SavePoint.Read(PlayerPrefs.GetString("knot.v1"));
        chart=choosing=solo=flight=paused=controls=multiplayer=false;
        practice=playing=online=waiting=saving=lost=false;
        if(world) Destroy(world);
        SceneManager.LoadScene("01_Lobby");
    }
    void Play(GameState start)
    {
        info=""; playing=true; safe=new SavePoint(start);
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
        if(Keyboard.current?.escapeKey.wasPressedThisFrame==true) {
            if(chart) ToggleChart();
            else if(playing && !lost) TogglePause();
            else if(choosing) choosing=false;
            else if(!playing && !waiting) controls=practice=multiplayer=false;
        }
        if(!playing) return;
        if(!lost && (!paused || chart) && Keyboard.current?.mKey.wasPressedThisFrame==true) ToggleChart();
        if(solo && !paused) SoloControls();
        if(online && !saving && !lost && Time.unscaledTime-lastPacket>2) NetworkError("Sin conexión");
        for(int i=0;i<party;i++) {
            var k=Keyboard.current;
            int mask=0;
            Vector2 axis=default;
            if(k!=null) {
                for(int j=0;j<6;j++) if(k[keys[i][j]].isPressed) mask|=1<<j;
                axis=i==0 ? new Vector2(k.rightArrowKey.ReadValue()-k.leftArrowKey.ReadValue(), k.upArrowKey.ReadValue()-k.downArrowKey.ReadValue())
                    : new Vector2(k.dKey.ReadValue()-k.aKey.ReadValue(),k.wKey.ReadValue()-k.sKey.ReadValue());
            }
            if(solo && k!=null) {
                axis+=new Vector2(k.dKey.ReadValue()-k.aKey.ReadValue(),k.wKey.ReadValue()-k.sKey.ReadValue());
            }
            if(Gamepad.all.Count>i) {
                var p=Gamepad.all[i];
                if(p.leftStick.ReadValue().magnitude>tuning.deadZone) axis=p.leftStick.ReadValue();
                mask|=(p.buttonEast.isPressed?1:0)|(p.buttonNorth.isPressed?2:0)|(p.buttonWest.isPressed?4:0)|
                    (p.buttonSouth.isPressed?8:0)|(p.rightShoulder.isPressed?16:0)|(p.leftShoulder.isPressed?32:0);
            }
            if(paused) { move[i]=Vector2.zero; edges[i]=0; down[i]=mask; continue; }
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
}
