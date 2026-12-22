using UnityEngine;

public partial class KnotGame
{
    void TogglePause()
    {
        paused=!paused;
        if(!online) Time.timeScale=paused?0:1;
        edges[0]=edges[1]=0;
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
            Box(new Rect(mid-134,16,268,48),InkBlue,.9f,16);
            TextAt(new Rect(mid-127,17,254,46),flight?"VUELO LIBRE":"EXPLORACIÓN EN SOLITARIO",13,Gold,true);
        } else {
            float separation=Vector2.Distance(s.position[0],s.position[1]);
            bool alert=separation>=tuning.warning;
            string color=alert?"FF7796":"CA95FF";
            Box(new Rect(mid-134,16,268,48),InkBlue,.9f,16);
            TextAt(new Rect(mid-116,20,232,22),$"HILO    {s.integrity:0}%     ·     {separation:0.0} / {tuning.radius:0} m"+(s.shield?"   + Escudo":""),12,alert?color:Cream,true);
            Box(new Rect(mid-115,46,230,6),"483457",1,3);
            Box(new Rect(mid-115,46,2.3f*s.integrity,6),color,1,3);
        }
        if(online) TextAt(new Rect(uiWidth-238,20,120,34),code,15,Gold,true);
        if(!paused && Button(new Rect(uiWidth-111,18,92,34),online?"Menú":"II    Pausa")) TogglePause();
        float bottom=uiHeight-18;
        for(int i=0;i<party;i++) {
            int hero=Hero(i);
            float x=i==0?18:uiWidth-207;
            var tint=accents[hero];
            int slots=Slots;
            Box(new Rect(x,bottom-44-24*slots,189,44+24*slots),InkBlue,.9f,13);
            float top=bottom-44-24*slots;
            GUI.DrawTexture(new Rect(x+8,top+3,38,38),cast[hero].texture,ScaleMode.ScaleToFit);
            TextAt(new Rect(x+51,top+4,124,34),"P"+(i+1)+"   "+heroes[hero],16,tint,false,true);
            for(int k=0;k<slots;k++) {
                float remain=s.cooldown[i*4+k];
                float y=top+42+k*24;
                Box(new Rect(x+12,y,24,19),remain>0?"8F819B":tint,1,5);
                TextAt(new Rect(x+12,y,24,19),(i==0?"1234":"HJKL")[k].ToString(),12,InkBlue,true);
                TextAt(new Rect(x+43,y,135,19),names[hero,k],12,remain>0?"C3B3CB":Cream);
                if(remain>0) {
                    TextAt(new Rect(x+151,y,34,19),remain.ToString("0.0"),11,Gold,true);
                    Box(new Rect(x+43,y+19,127*(1-remain/tuning.cooldown[k]),2),tint);
                }
            }
        }
        Box(new Rect(mid-252,bottom-44,504,44),InkBlue,.84f,16);
        TextAt(new Rect(mid-241,bottom-44,482,44),info.Length>0?info:Hint(),13,Cream,true);
        if(!paused && Button(new Rect(uiWidth-111,58,92,31),"M   Mapa")) ToggleChart();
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
            TextAt(new Rect(mid-160,y+380,320,44),info.Length>0?info:online?"La partida en línea sigue activa.":"Esc   ·   Volver al juego",12,Lilac,true);
        }
    }
}
