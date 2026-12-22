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
        for(int i=0;i<2;i++) useA[i]=PlayerPrefs.GetInt("xbox.jumpA."+i,1)!=0;
        swapPads=PlayerPrefs.GetInt("xbox.swap",0)!=0;
        DontDestroyOnLoad(gameObject);
        view=gameObject.AddComponent<Camera>();
        view.orthographic=true; view.orthographicSize=6;
        view.clearFlags=CameraClearFlags.SolidColor;
        view.backgroundColor=new Color(.055f,.043f,.14f);
        transform.position=new Vector3(0,0,-10);
        Time.fixedDeltaTime=1f/60;
        Physics2D.gravity=Vector2.down*tuning.gravity;
        InitArt(); RiftArt(); MirrorArt(); InitCombatArt(); LoadMonsters();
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
        singleSave=SavePoint.Read(PlayerPrefs.GetString("knot.solo.v1"));
        localSave=SavePoint.Read(PlayerPrefs.GetString("knot.v1"));
        if(solo && !practice) soloPortrait=portrait;
        chart=choosing=solo=flight=paused=controls=multiplayer=false;
        practice=playing=online=waiting=saving=lost=false;
        if(world) Destroy(world);
        SceneManager.LoadScene("01_Lobby");
    }
    void Play(GameState start)
    {
        objectiveStart=Time.time;
        info=""; playing=true; safe=new SavePoint(start);
        SceneManager.LoadScene("02_Game");
        Build(start.Copy());
    }
    void Store(SavePoint point)
    {
        if(solo) point.snapshot.roster=Rules.Pair(portrait,(portrait+1)%3);
        PlayerPrefs.SetString(solo?"knot.solo.v1":"knot.v1",JsonUtility.ToJson(point)); PlayerPrefs.Save();
    }
    void Save()
    {
        Store(safe);
        if(online && host) { saving=true; KnotSave(JsonUtility.ToJson(safe)); }
        else Lobby();
    }
    bool suppressPortalClick;
    void Update()
    {
        DetectDevice();
        // A click that travels through the map belongs to the UI until release.
        if(Mouse.current==null || !Mouse.current.leftButton.isPressed) suppressPortalClick=false;
        else if(paused || !playing) suppressPortalClick=true;
        bool wasPaused=paused;
        var pad=Controller;
        if(Keyboard.current?.escapeKey.wasPressedThisFrame==true || pad.Tap(StartKey) && playing ||
            pad.Tap(East) && (paused || !playing)) {
            if(comparing) comparing=false;
            else if(chart) ToggleChart();
            else if(playing && !lost) TogglePause();
            else if(choosing) choosing=false;
            else if(!playing && !waiting) controls=practice=multiplayer=false;
        }
        if(MenuId==8 && Keyboard.current is Keyboard kb) {
            if(kb.leftArrowKey.wasPressedThisFrame) SetMode(false);
            if(kb.rightArrowKey.wasPressedThisFrame) SetMode(true);
            if(kb.enterKey.wasPressedThisFrame) { LaunchCampaign(); return; }
        }
        Navigate();
        if(!playing) return;
        if(wasPaused && !paused) {
            down[0]=down[1]=127; return;
        }
        if(s.transition!=0) { move[0]=move[1]=Vector2.zero; edges[0]=edges[1]=0; return; }
        if(!lost && (!paused || chart) && (Keyboard.current?.mKey.wasPressedThisFrame==true || pad.Tap(Select))) ToggleChart();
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
            var p=pads[PadIndex(i)];
            if(p.stick.sqrMagnitude>tuning.deadZone*tuning.deadZone) axis=p.stick;
            int player=online && !host?1:i;
            bool fox=Hero(player)==0;
            if(p.connected && (!online || i==0)) mask|=XboxActions(p.held,useA[solo || online?0:i],fox);
            Vector2 aim=axis;
            if(p.look.sqrMagnitude>.05f) aim=p.look;
            if((fox || Hero(player)==2) && mouseAim && !usingPad && p.look==Vector2.zero && Mouse.current!=null && (!online || i==0)) {
                var pointer=Mouse.current.position.ReadValue();
                aim=(Vector2)view.ScreenToWorldPoint(pointer)-bodies[player].position;
                if(fox && !suppressPortalClick && Mouse.current.leftButton.isPressed && !(pointer.y>Screen.height*.72f && pointer.x>Screen.width*.78f) && !paused) mask|=64;
            }
            aimInput[i]=aim.sqrMagnitude>.04f?aim.normalized:Vector2.zero;
            if(fox && k!=null && k[i==0?Key.Q:Key.T].isPressed) mask|=64;
            if(paused) { move[i]=Vector2.zero; edges[i]=0; down[i]=mask; continue; }
            move[i]=Vector2.ClampMagnitude(axis,1);
            edges[i]|=mask & ~down[i]; down[i]=mask;
        }
    }
    InputFrame Read(int i,int id,uint tick)
    {
        var result=new InputFrame{tick=tick,playerId=id,move=move[i],aim=aimInput[i],pressed=edges[i],held=down[i]};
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
