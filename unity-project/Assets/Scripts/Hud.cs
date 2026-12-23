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
    void DrawHearts(int player)
    {
        int hero=Hero(player), max=GameState.MaxHearts(hero);
        float half=max*11+(s.shield?11:0);
        float center=player==0?HealthInset+half:uiWidth-HealthInset-half;
        float y=uiHeight-38;
        Box(new Rect(center-half-6,y-13,half*2+12,27),InkBlue,.9f,13);
        if(s.shield) {
            Stamp(hudIcons[14],center+half-11,y,21,21);
            center-=11;
        }
        if(hero==1) {
            float x=player==0?HealthInset:uiWidth-HealthInset-184;
            Box(new Rect(x,y-57,184,39),InkBlue,.9f,10);
            Stamp(tonicFlask,x+17,y-38,26,26);
            TextAt(new Rect(x+30,y-51,50,26),s.tonicLeft>0?$"{s.tonicLeft:0.0}s":$"×{s.tonicCharges}",13,"8DEFFF",true);
            for(int k=0;k<2;k++) {
                float px=x+91+k*50;
                string tint=k==0?"63FFD2":"FF4149";
                GUI.color=Ink(tint);
                Stamp(hudIcons[14],px,y-38,22,22);
                GUI.color=Color.white;
                string value=k==1?s.rubyGuards.ToString():s.jadeGuards.ToString();
                TextAt(new Rect(px+10,y-51,30,26),value,14,tint,true);
            }
            if(s.jadeHalves>0)
                TextAt(new Rect(x,y-79,184,21),$"Jade en reserva  {s.jadeHalves*.5f:0.#}",12,Mint,true);
        }
        for(int j=0;j<max;j++) {
            float x=center+(j-(max-1)*.5f)*22;
            float fill=s.Hearts(hero)-j;
            Stamp(fill>=1?heart:hudIcons[13],x,y,21,21);
            if(fill>0 && fill<1) GUI.DrawTextureWithTexCoords(new Rect(x-10.5f,y-10.5f,10.5f,21),heart.texture,new Rect(0,0,.5f,1));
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
        float y=(solo && !flight?24:77)-6*(1-opacity);
        Box(new Rect(mid-190,y,380,60),InkBlue,.84f,20);
        TextAt(new Rect(mid-185,y+5,370,25),"Encuentra todos los nodos",19,Gold,true,true);
        TextAt(new Rect(mid-185,y+29,370,23),"Toca los rombos para que el portal brille en dorado.",13,Cream,true);
        GUI.color=original;
    }
    void DoctorBar(float mid,float health)
    {
        float y=solo && !flight?14:72;
        Box(new Rect(mid-193,y,386,52),InkBlue,.93f,16);
        TextAt(new Rect(mid-160,y+3,320,26),Cathedral?(s.foes[0].Warded?"Messifer   ·   Aura invulnerable":s.foes[0].wave==3?"Messifer   ·   Último aliento":health<=.5f?"Messifer   ·   El sello roto":"Messifer   ·   La noche del ruido"):Grove?"Madremonte   ·   El olvido":"Médico de la Peste",18,Gold,true,true);
        Box(new Rect(mid-163,y+31,326,10),"443449",1,5);
        Box(new Rect(mid-163,y+31,326*health,10),Cathedral?"E23654":"9FD947",1,5);
        Box(new Rect(mid-161,y+32,322*health,3),Cathedral?"FFBA60":"DEFF95",.85f,2);
        string alert=FloorAlert();
        if(Cathedral || alert.Length>0) {
            Box(new Rect(mid-166,y+54,332,26),InkBlue,.85f,10);
            TextAt(new Rect(mid-166,y+54,332,26),alert.Length>0?alert:MesiferHint(s.foes[0]),14,Cream,true,true);
        }
        for(int side=-1;side<=1;side+=2) {
            Jewel(mid+side*174,y+36,8,Gold);
            Jewel(mid+side*174,y+36,4,InkBlue);
        }
    }
    void Hud()
    {
        float mid=uiWidth*.5f;
        int total=s.arena?0:Count(Rules.Mask(s.levelId));
        float width=141+total*11;
        Box(new Rect(14,14,width,28),InkBlue,.57f,14);
        TextAt(new Rect(24,14,118,28),Cathedral?"Monserrate":Grove?"El olvido":s.arena?"Cuarentena":titles[s.levelId-1],12,Cream,true,true);
        for(int i=0;i<total;i++) {
            float x=148+i*11;
            Jewel(x,28,6,Gold);
            if((s.nodes&(1<<i))==0) Jewel(x,28,3.5f,InkBlue);
        }
        Face(21+width,13,30,s.levelId);
        float doctor=Grove?(float)s.foes[0].hp/MemoryLife:Cathedral?(float)s.foes[0].hp/MesiferLife(party):DoctorHealth(s,party);
        if(doctor>0 && !paused && !lost && !chart) DoctorBar(mid,doctor);
        else if(!paused && !lost && !chart && s.transition==0 && s.bonus<=0 && Full) {
            string action=flight?"Desactiva el vuelo para entrar":solo?"Acércate para activar":"Acercaos juntos para activar";
            var banner=new Rect(mid-181,flight?68:17,362,38);
            Box(banner,InkBlue,.94f,16);
            Jewel(mid-163,banner.center.y,6,Gold);
            TextAt(banner,"Portal listo   ·   "+action,15,Gold,true,true);
        } else if(!s.arena) ObjectiveNotice(mid);
        if(solo && !paused && s.phase>0 && !s.campaignComplete) TextAt(new Rect(mid-240,16,480,34),DeviceHint(),15,Gold,true);
        if(solo) {
            if(flight) {
                Box(new Rect(mid-75,16,150,32),InkBlue,.9f,14);
                TextAt(new Rect(mid-75,16,150,32),"VUELO LIBRE",13,Gold,true);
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
        if(!paused && !lost) Radar();
        if(chart && !lost) { DrawChart(); return; }
        if(paused || lost) PauseGuide(mid);
    }
}
