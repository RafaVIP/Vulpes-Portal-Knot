using UnityEngine;

public partial class KnotGame
{
    void TogglePause()
    {
        paused=!paused;
        if(!online) Time.timeScale=paused?0:1;
        edges[0]=edges[1]=0;
    }
    const float WheelOffset=100;
    const float WheelInset=98;
    const float HealthInset=196;
    public static Rect PandaResources(int player,float width,float height,bool reserve)
    {
        float w=reserve?158:130;
        return new Rect(player==0?HealthInset-6:width-HealthInset+6-w,height-36,w,23);
    }

    void DrawPandaResources(int player)
    {
        var row=PandaResources(player,uiWidth,uiHeight,s.jadeHalves>0);
        Box(row,InkBlue,.91f,11);
        float x=row.x,y=row.center.y;
        Stamp(tonicFlask,x+12,y,18,18);
        string tonic=s.tonicLeft>0?$"{s.tonicLeft:0.0}s":$"×{s.tonicCharges}";
        TextAt(new Rect(x+21,row.y,32,row.height),tonic,12,"8DEFFF",true);
        var old=GUI.color;
        for(int k=0;k<2;k++) {
            float px=k==0?x+64:row.xMax-29;
            string tint=k==0?"63FFD2":"FF555F";
            GUI.color=Ink(tint);
            Stamp(hudIcons[14],px,y,16,16);
            GUI.color=old;
            string count=k==0?s.jadeGuards.ToString():s.rubyGuards.ToString();
            TextAt(new Rect(px+8,row.y,19,row.height),count,12,tint,true);
        }
        if(s.jadeHalves>0)
            TextAt(new Rect(x+90,row.y,30,row.height),$"+{s.jadeHalves*.5f:0.#}",11,Mint,true);
    }

    void DrawHearts(int player)
    {
        int hero=Hero(player), max=s.HeartCapacity(hero);
        float half=max*11+(s.shield?11:0);
        float center=player==0?HealthInset+half:uiWidth-HealthInset-half;
        float y=uiHeight-(hero==1?53:38);
        Box(new Rect(center-half-6,y-13,half*2+12,27),InkBlue,.9f,13);
        if(s.shield) {
            Stamp(hudIcons[14],center+half-11,y,21,21);
            center-=11;
        }
        if(hero==1) DrawPandaResources(player);
        for(int j=0;j<max;j++) {
            float x=center+(j-(max-1)*.5f)*22;
            float fill=s.Hearts(hero)-j;
            Stamp(fill>=1?heart:hudIcons[13],x,y,21,21);
            if(fill>0 && fill<1) {
                var r=heart.rect; var tex=heart.texture;
                GUI.DrawTextureWithTexCoords(new Rect(x-10.5f,y-10.5f,10.5f,21),tex,
                    new Rect(r.x/tex.width,r.y/tex.height,.5f*r.width/tex.width,r.height/tex.height));
            }
        }
    }
    float objectiveStart;
    void ObjectiveNotice(float mid)
    {
        float age=Time.time-objectiveStart;
        if(paused || lost || Full || s.transition!=0 || s.phase!=0 || age>=5) return;
        float opacity=Mathf.SmoothStep(0,1,Mathf.Min(age*4,(5-age)*2));
        var original=GUI.color;
        GUI.color=new Color(1,1,1,opacity);
        if(plan!=null) {
            // Leave the central shaft and upper portal visible during the opening jump.
            float top=49-5*(1-opacity);
            Box(new Rect(14,top,214,28),InkBlue,.86f*opacity,13);
            TextAt(new Rect(18,top,206,28),"Recoge los rombos para abrir el portal",12,Cream,true);
            GUI.color=original;
            return;
        }
        float y=(solo && !flight?24:77)-6*(1-opacity);
        Box(new Rect(mid-190,y,380,60),InkBlue,.84f*opacity,20);
        TextAt(new Rect(mid-185,y+5,370,25),"Encuentra todos los nodos",19,Gold,true,true);
        TextAt(new Rect(mid-185,y+29,370,23),"Toca los rombos para que el portal brille en dorado.",13,Cream,true);
        GUI.color=original;
    }
    // Keep the whole flight path clear, including the wind-up and recovery.
    bool GroveFlightPhase => Grove && s.foes[0].wave>0 && s.foes[0].hp>0;
    public static Rect GroveFlightBar(float width,float height) =>
        new Rect(width*.5f-193,height-128,386,52);
    public static Rect GroveRootNotice(float width,float height) =>
        new Rect(width*.5f-122,height-71,244,26);

    // A low plague ring crosses the bottom of the screen. A high ring or a rising
    // volley needs the top clear. Pick once from the origin and aim, not each projectile.
    public static Rect ArenaBossPanel(Foe boss,float width,float height)
    {
        bool rising=boss.attack==PlagueVolley && (boss.cycle==Warning || boss.cycle==Strike)
            && boss.target.y>boss.pos.y+.65f;
        bool above=boss.doctor && boss.pos.y<2.85f && !rising;
        return new Rect(width*.5f-122,above?8:height-(boss.doctor?54:82),244,42);
    }
    public static Rect ArenaBossHint(float width,float height) =>
        new Rect(width*.5f-122,height-37,244,29);

    void CompactBossBar(Foe boss,float health)
    {
        var panel=ArenaBossPanel(boss,uiWidth,uiHeight);
        float mid=panel.center.x,y=panel.y;
        string name=boss.doctor?"Médico de la Peste":boss.Warded?"Messifer   ·   Aura invulnerable":
            boss.wave==3?"Messifer   ·   Último aliento":health<=.5f?"Messifer   ·   El sello roto":"Messifer   ·   La noche del ruido";
        Box(panel,InkBlue,.94f,14);
        TextAt(new Rect(mid-118,y+1,236,23),name,15,Gold,true,true);
        Box(new Rect(mid-98,y+26,196,8),"443449",1,4);
        Box(new Rect(mid-98,y+26,196*health,8),boss.doctor?"9FD947":"E23654",1,4);
        Box(new Rect(mid-96,y+27,192*health,2),boss.doctor?"DEFF95":"FFBA60",.85f,1);
        for(int side=-1;side<=1;side+=2) Jewel(mid+side*108,y+30,5,Gold);
        if(boss.doctor) return;
        string alert=FloorAlert();
        if(alert.Length==0) alert=MesiferHint(boss);
        var notice=ArenaBossHint(uiWidth,uiHeight);
        Box(notice,InkBlue,.91f,10);
        TextAt(notice,alert,12,Cream,true,true);
    }

    void BossBar(float mid,float health)
    {
        if(s.arena && !Grove) { CompactBossBar(s.foes[0],health); return; }
        Rect panel=GroveFlightPhase?GroveFlightBar(uiWidth,uiHeight):
            new Rect(mid-193,solo && !flight?14:72,386,52);
        float y=panel.y;
        Box(panel,InkBlue,.93f,16);
        TextAt(new Rect(mid-160,y+3,320,26),Grove?(s.foes[0].Warded?"Madremonte   ·   Derrota a sus guardianes":s.foes[0].wave>0?"Madremonte   ·   Furia del bosque":"Madremonte   ·   El olvido"):"Médico de la Peste",18,Gold,true,true);
        Box(new Rect(mid-163,y+31,326,10),"443449",1,5);
        Box(new Rect(mid-163,y+31,326*health,10),"9FD947",1,5);
        Box(new Rect(mid-161,y+32,322*health,3),"DEFF95",.85f,2);
        string alert=Grove?FloorAlert():"";
        if(alert.Length>0) {
            var notice=GroveFlightPhase?GroveRootNotice(uiWidth,uiHeight):new Rect(mid-166,y+54,332,26);
            Box(notice,InkBlue,.85f,10);
            TextAt(notice,alert,14,Cream,true,true);
        }
        for(int side=-1;side<=1;side+=2) {
            Jewel(mid+side*174,y+36,8,Gold);
            Jewel(mid+side*174,y+36,4,InkBlue);
        }
    }
    void Hud()
    {
        DrawEnemyHud();
        float mid=uiWidth*.5f;
        int total=s.arena?0:Count(Rules.Mask(s.levelId));
        float width=169+total*11;
        Box(new Rect(14,14,width,28),InkBlue,.57f,14);
        bool poison=s.arena && s.levelId==3 && FloorAlert().Length>0;
        TextAt(new Rect(24,14,146,28),poison?"¡Veneno! Busca altura":Cathedral?"Monserrate":Grove?"El olvido":s.arena?"Cuarentena":titles[s.levelId-1],12,poison?Gold:Cream,true,true);
        for(int i=0;i<total;i++) {
            float x=176+i*11;
            Jewel(x,28,6,Gold);
            if((s.nodes&(1<<i))==0) Jewel(x,28,3.5f,InkBlue);
        }
        Face(21+width,13,30,s.levelId);
        float doctor=Grove?(float)s.foes[0].hp/MemoryLife:Cathedral?(float)s.foes[0].hp/MesiferLife(party):DoctorHealth(s,party);
        if(doctor>0 && !paused && !lost && !chart) BossBar(mid,doctor);
        else if(!paused && !lost && !chart && s.transition==0 && s.bonus<=0 && Full) {
            string action=flight?"Desactiva el vuelo para entrar":solo?"Acércate para activar":"Acercaos juntos para activar";
            var banner=new Rect(mid-181,flight?68:17,362,38);
            Box(banner,InkBlue,.94f,16);
            Jewel(mid-163,banner.center.y,6,Gold);
            TextAt(banner,Fracturing?"Cayó un pilar. La realidad se fractura…":"Portal listo   ·   "+action,15,Gold,true,true);
        } else if(!s.arena) ObjectiveNotice(mid);
        if(solo && !paused && s.phase>0 && !s.campaignComplete) TextAt(new Rect(mid-240,16,480,34),DeviceHint(),15,Gold,true);
        if(solo) {
            if(flight) {
                var label=new Rect(s.arena && s.levelId==3?14:mid-75,s.arena && s.levelId==3?50:16,150,32);
                Box(label,InkBlue,.9f,14);
                TextAt(label,"VUELO LIBRE",13,Gold,true);
            }
        }
        if(online) TextAt(new Rect(uiWidth-238,20,120,34),code,15,Gold,true);
        if(!paused && !lost) {
            var pause=new Rect(uiWidth-52,16,32,32);
            Box(pause,InkBlue,.88f,16);
            string tint=pause.Contains(Event.current.mousePosition)?Gold:Cream;
            Box(new Rect(pause.x+10,pause.y+9,4,14),tint,1,1);
            Box(new Rect(pause.x+18,pause.y+9,4,14),tint,1,1);
            if(GUI.Button(pause,GUIContent.none,GUIStyle.none)) TogglePause();
        }
        for(int i=0;i<party;i++) { Wheel(i); DrawHearts(i); }
        if(!paused && !lost) {
            var matrix=GUI.matrix;
            // Keep the radar tucked against the bezel, clear of the portal approach.
            if(plan!=null) GUI.matrix=AroundHudPoint(matrix,new Vector2(uiWidth-20,59),0,.78f);
            Radar();
            GUI.matrix=matrix;
        }
        if(chart && !lost) { DrawChart(); return; }
        if(paused || lost) PauseGuide(mid);
    }
}
