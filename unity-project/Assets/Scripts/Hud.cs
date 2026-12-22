using UnityEngine;

public partial class KnotGame
{
    void TogglePause()
    {
        paused=!paused;
        if(!online) Time.timeScale=paused?0:1;
        edges[0]=edges[1]=0;
    }
    void DrawHearts(int player)
    {
        int hero=Hero(player), max=GameState.MaxHearts(hero);
        float center=player==0?104:uiWidth-104, y=uiHeight-198;
        Box(new Rect(center-max*11-6,y-13,max*22+12,27),InkBlue,.9f,13);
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
    void Hud()
    {
        float mid=uiWidth*.5f;
        Box(new Rect(18,16,259,54),InkBlue,.88f,14);
        Jewel(47,43,28,Gold); Jewel(47,43,25,"2D1D43");
        TextAt(new Rect(27,29,40,27),s.levelId.ToString("00"),16,Gold,true,true);
        TextAt(new Rect(76,20,194,29),titles[s.levelId-1],18,Cream,false,true);
        int total=Count(Rules.Mask(s.levelId));
        for(int i=0;i<total;i++) {
            Jewel(82+i*16,56,8,Gold);
            if((s.nodes&(1<<i))==0) Jewel(82+i*16,56,5,InkBlue);
        }
        TextAt(new Rect(83+total*16,45,114,22),$"{Count(s.nodes)} / {total}  NODOS",10,Gold);
        if(solo) {
            if(flight || s.shield) {
                Box(new Rect(mid-75,16,150,32),InkBlue,.9f,14);
                TextAt(new Rect(mid-75,16,150,32),flight?"VUELO LIBRE":"Escudo",13,Gold,true);
            }
        } else {
            float separation=Vector2.Distance(s.position[0],s.position[1]);
            bool alert=separation>=tuning.warning;
            string color=s.portalDelay>0?"71F9FF":alert?"FF7796":"CA95FF";
            Box(new Rect(mid-134,16,268,48),InkBlue,.9f,16);
            if(s.portalDelay>0)
                TextAt(new Rect(mid-129,20,258,22),$"HILO {s.integrity:0}%   ·   {separation:0.0} m   ·   LIBRE {Mathf.Ceil(s.portalDelay*10)/10:0.0} s",12,color,true);
            else TextAt(new Rect(mid-116,20,232,22),$"HILO    {s.integrity:0}%     ·     {separation:0.0} / {tuning.radius:0} m"+(s.shield?"   + Escudo":""),12,alert?color:Cream,true);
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
        float bottom=uiHeight-18;
        for(int i=0;i<party;i++) { Wheel(i); DrawHearts(i); }
        if(!paused && !lost) Radar();
        Box(new Rect(mid-252,bottom-44,504,44),InkBlue,.84f,16);
        TextAt(new Rect(mid-241,bottom-44,482,44),info.Length>0?info:DeviceHint(),13,Cream,true);

        if(chart && !lost) { DrawChart(); return; }
        if(paused || lost) {
            Box(new Rect(0,0,uiWidth,uiHeight),"09061C",.66f);
            float y=uiHeight/2-218;
            Box(new Rect(mid-186,y,372,436),"19152F",.99f,18);
            TextAt(new Rect(mid-170,y+12,340,48),lost?"Conexión interrumpida":online?"Partida en curso":"Pausa",27,Gold,true,true);
            Bindings(mid-151,y+60);
            if(!lost && Button(new Rect(mid-151,y+236,302,42),"Volver al juego",true)) TogglePause();
            if(!practice && (!online || host) && !saving && Button(new Rect(mid-151,y+290,302,37),"Guardar y salir   ·   "+(safe.snapshot.checkpoint?"Arco":"Inicio"))) Save();
            AudioButton(mid-151,y+342);
            if(!saving && Button(new Rect(mid-32,y+342,183,30),"Salir sin guardar")) Lobby();
            if(practice && Button(new Rect(mid-151,y+290,302,37),"Cambiar de mapa")) { Lobby(); practice=true; }
            TextAt(new Rect(mid-160,y+380,320,44),info.Length>0?info:online?"La partida en línea sigue activa.":usingPad?"Menú   ·   Volver al juego":"Esc   ·   Volver al juego",12,Lilac,true);
        }
    }
}
