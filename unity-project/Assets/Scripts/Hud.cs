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
    static void ShieldIcon(float x,float y)
    {
        // Taper the base to a point and leave a bright rim around the face.
        Jewel(x,y+2,11,"9BFFF4");
        Box(new Rect(x-8,y-8,16,12),"9BFFF4",1,3);
        Jewel(x,y+2,7,"26769D");
        Box(new Rect(x-6,y-6,12,9),"26769D",1,2);
        Box(new Rect(x-5,y-5,5,8),"56DFEA",1,2);
    }
    void DrawHearts(int player)
    {
        int hero=Hero(player), max=GameState.MaxHearts(hero);
        float half=max*11+(s.shield?11:0);
        float center=player==0?HealthInset+half:uiWidth-HealthInset-half;
        float y=uiHeight-38;
        Box(new Rect(center-half-6,y-13,half*2+12,27),InkBlue,.9f,13);
        if(s.shield) {
            ShieldIcon(center+half-11,y);
            center-=11;
        }
        for(int j=0;j<max;j++) {
            float x=center+(j-(max-1)*.5f)*22;
            bool full=j<s.Hearts(hero);
            string color=full?"FF5471":"634866";
            Jewel(x,y+1,11,color);
            Box(new Rect(x-9,y-7,10,10),color,1,5);
            Box(new Rect(x-1,y-7,10,10),color,1,5);
            if(full) Box(new Rect(x-6,y-5,3,2),"FFCED4",1,1);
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
        TextAt(new Rect(mid-185,y+29,370,23),s.levelId==3?"Entra al santuario cuando hayas reunido todos los nodos.":"Solo así se abrirá el portal para completar el nivel.",13,Cream,true);
        GUI.color=original;
    }
    void DoctorBar(float mid,float health)
    {
        float y=solo && !flight?14:72;
        Box(new Rect(mid-193,y,386,52),InkBlue,.93f,16);
        TextAt(new Rect(mid-160,y+3,320,26),Cathedral?(s.foes[0].Warded?"Mesifer   ·   Aura invulnerable":s.foes[0].wave==3?"Mesifer   ·   Último aliento":health<=.5f?"Mesifer   ·   El sello roto":"Mesifer   ·   La noche del ruido"):Grove?"Madremonte   ·   El olvido":"Médico de la Peste",18,Gold,true,true);
        Box(new Rect(mid-163,y+31,326,10),"443449",1,5);
        Box(new Rect(mid-163,y+31,326*health,10),Cathedral?"E23654":"9FD947",1,5);
        Box(new Rect(mid-161,y+32,322*health,3),Cathedral?"FFBA60":"DEFF95",.85f,2);
        if(Cathedral) {
            Box(new Rect(mid-166,y+54,332,26),InkBlue,.85f,10);
            TextAt(new Rect(mid-166,y+54,332,26),MesiferHint(s.foes[0]),14,Cream,true,true);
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
        else if(s.arena) {
            if(Full && !paused && !chart && s.transition==0) {
                var banner=new Rect(mid-165,solo?20:76,330,38);
                Box(banner,InkBlue,.94f,16);
                TextAt(banner,"Portal abierto   ·   Avanza a la derecha",15,"95FFDF",true,true);
            }
        } else ObjectiveNotice(mid);
        if(solo && !paused && s.phase>0 && !s.campaignComplete) TextAt(new Rect(mid-240,16,480,34),DeviceHint(),15,Gold,true);
        if(solo) {
            if(flight) {
                Box(new Rect(mid-75,16,150,32),InkBlue,.9f,14);
                TextAt(new Rect(mid-75,16,150,32),"VUELO LIBRE",13,Gold,true);
            }
        } else {
            float separation=Vector2.Distance(s.position[0],s.position[1]);
            bool alert=separation>=tuning.warning;
            string color=s.portalProtection>0?"71F9FF":alert?"FF7796":"CA95FF";
            Box(new Rect(mid-134,16,268,48),InkBlue,.9f,16);
            if(s.portalProtection>0)
                TextAt(new Rect(mid-129,20,258,22),$"HILO {s.integrity:0}%   ·   {separation:0.0} m   ·   LIBRE {Mathf.Ceil(s.portalProtection*10)/10:0.0} s",12,color,true);
            else TextAt(new Rect(mid-116,20,232,22),$"HILO    {s.integrity:0}%     ·     {separation:0.0} / {tuning.radius:0} m",12,alert?color:Cream,true);
            Box(new Rect(mid-115,46,230,6),"483457",1,3);
            Box(new Rect(mid-115,46,2.3f*Mathf.Clamp(s.integrity,0,100),6),color,1,3);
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
