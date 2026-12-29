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
    void Awake()
    {
        LoadBindings();
        LoadXbox();
        swapPads=PlayerPrefs.GetInt("xbox.swap",0)!=0;
        DontDestroyOnLoad(gameObject);
        view=gameObject.AddComponent<Camera>();
        view.orthographic=true; view.orthographicSize=6;
        view.clearFlags=CameraClearFlags.SolidColor;
        view.backgroundColor=new Color(.055f,.043f,.14f);
        transform.position=new Vector3(0,0,-10);
        Time.fixedDeltaTime=1f/60;
        Physics2D.gravity=Vector2.down*tuning.gravity;
        InitArt(); RiftArt(); MirrorArt(); InitCombatArt();
        CreateLedges();
        InitInterface();
        LoadPoses();
        StartCoroutine(LoadConfig());
        Lobby();
        if(KnotInvitation()!=0) OpenDirect(false);
    }
    void Lobby()
    {
        Time.timeScale=1;
        KnotClose();
        RestoreKeys();
        if(direct) code="";
        direct=serverMode=false;
        singleSave=SavePoint.Read(PlayerPrefs.GetString("knot.solo.v1"));
        localSave=SavePoint.Read(PlayerPrefs.GetString("knot.v1"));
        if(solo && !practice) soloPortrait=portrait;
        reading=false; endingStart=0;
        chart=choosing=solo=flight=paused=controls=multiplayer=false;
        practice=playing=online=waiting=saving=lost=false;
        ClearAtlas();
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
        if(online && host && !direct) { saving=true; KnotSave(JsonUtility.ToJson(safe)); }
        else Lobby();
    }
    bool suppressPortalClick;
    void Update()
    {
        if(direct && waiting) return;
        if(controls && capture>=0) { CaptureBinding(); return; }
        DetectDevice();
        if(reading) { ReadInput(); return; }
        if(playing && s.campaignComplete) {
            if(endingStart<=0) endingStart=Time.unscaledTime;
            if(Time.unscaledTime-endingStart>5.9f && (Controller.Tap(South|East|StartKey) || Keyboard.current?.enterKey.wasPressedThisFrame==true || Keyboard.current?.escapeKey.wasPressedThisFrame==true)) Lobby();
            return;
        }
        if(controls && padSlot>=0) { CaptureXbox(); return; }
        // A click that travels through the map belongs to the UI until release.
        if(Mouse.current==null || !Mouse.current.leftButton.isPressed) suppressPortalClick=false;
        else if(paused || !playing) suppressPortalClick=true;
        bool wasPaused=paused;
        var pad=Controller;
        if(Keyboard.current?.escapeKey.wasPressedThisFrame==true || pad.Tap(StartKey) && playing ||
            pad.Tap(East) && (paused || !playing)) {
            if(fieldGuide) CloseGuide();
            else if(apothecary) apothecary=false;
            else if(comparing) comparing=false;
            else if(controls) controls=false;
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
        if(fieldGuide) GuideKeys();
        Navigate();
        if(!playing) return;
        if(wasPaused && !paused) {
            down[0]=down[1]=127; return;
        }
        if(s.transition!=0) { move[0]=move[1]=Vector2.zero; edges[0]=edges[1]=0; return; }
        if(s.chase.stage==0 && !lost && (!paused || chart) && (Tapped(MapKey) || MapPressed())) ToggleChart();
        if(solo && !paused && s.chase.stage==0) SoloControls();
        if(online && !saving && !lost && Time.unscaledTime-lastPacket>12) NetworkError("Sin conexión");
        for(int i=0;i<party;i++) {
            int mask=0;
            for(int j=0;j<6;j++) if(Held(i*PlayerStride+j)) mask|=1<<j;
            Vector2 axis=WalkKeys(i);
            Vector2 arrows=solo?WalkKeys(1-soloMovement):Vector2.zero;
            if(solo) axis=WalkKeys(soloMovement);
            var p=pads[PadIndex(i)];
            if(p.stick.sqrMagnitude>tuning.deadZone*tuning.deadZone) axis=p.stick;
            int player=online && !host?1:i;
            bool chasing=s.chase.stage==LastPursuit.Running;
            if(chasing && solo && Tapped(ChangeHero)) edges[i]|=32;
            bool fox=(chasing?s.chase.team[player].hero:Hero(player))==0;
            if(p.connected && (!online || i==0)) mask|=XboxActions(p.held,layouts[solo || online?0:i],fox);
            Vector2 aim=solo && !usingPad?Vector2.right*facing[i]:axis;
            if(p.look.sqrMagnitude>.05f) aim=p.look;
            if((fox || Hero(player)==2) && mouseAim && !usingPad && p.look==Vector2.zero && Mouse.current!=null && (!online || i==0)) {
                var pointer=Mouse.current.position.ReadValue();
                aim=(Vector2)view.ScreenToWorldPoint(pointer)-bodies[player].position;
            }
            if(arrows!=Vector2.zero && !usingPad) aim=arrows;
            aimInput[i]=aim.sqrMagnitude>.04f?aim.normalized:Vector2.zero;
            if(fox && (Held(i*PlayerStride+PortalKey) || (!online || i==0) && Held(PortalAlt))) mask|=64;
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
        if(online && s.tick%3==0) Receive(s);
    }
}
