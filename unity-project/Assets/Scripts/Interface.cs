using UnityEngine;

public partial class KnotGame
{
    bool multiplayer, practice;
    int page=1, portrait;
    void Portrait()
    {
        float anchor=Screen.width/Mathf.Min(Screen.width/900f,Screen.height/540f)-255;
        var img=cast[portrait].texture;
        float h=278, w=h*img.width/img.height;
        GUI.DrawTexture(new Rect(anchor-w/2,95,w,h),img);
        Panel(new Rect(anchor-131,374,262,60),"100E26",.87f);
        Label(new Rect(anchor-96,379,192,25),heroes[portrait],19,"FFDBA8",true);
        Label(new Rect(anchor-110,404,220,24),new[]{"Zorro interdimensional","Guardiana del bambú","Deslizamiento y hielo"}[portrait],12,"D5BBFA",true);
        if(Action(new Rect(anchor-130,379,32,48),"‹")) portrait=(portrait+2)%3;
        if(Action(new Rect(anchor+98,379,32,48),"›")) portrait=(portrait+1)%3;
    }
    static readonly string[,] names={
        {"Portal corto","Snap de inercia","Portal espejo","Doble umbral"},
        {"Rueda","Slam ancla","Pulso de bambú","Resonancia"},
        {"Panza-Jet","Estela gélida","Rebote","Buceo"}
    };
    static void Panel(Rect rect,string hex,float alpha=1)
    {
        var color=Ink(hex); color.a=alpha; GUI.color=color;
        GUI.DrawTexture(rect,Texture2D.whiteTexture); GUI.color=Color.white;
    }
    static void Label(Rect rect,string value,int size,string hex,bool center=false)
    {
        var style=new GUIStyle(GUI.skin.label){fontSize=size,alignment=center?TextAnchor.MiddleCenter:TextAnchor.MiddleLeft};
        style.normal.textColor=Ink(hex);
        GUI.Label(rect,value,style);
    }
    static bool Action(Rect rect,string value,bool highlight=false)
    {
        bool hover=rect.Contains(Event.current.mousePosition);
        Panel(rect,highlight?(hover?"FFDAAC":"FFBC82"):(hover?"58407F":"241D40"),.95f);
        Label(rect,value,13,highlight?"251733":"F6EBFF",true);
        return GUI.Button(rect,GUIContent.none,GUIStyle.none);
    }
    void OnGUI()
    {
        float scale=Mathf.Min(Screen.width/900f,Screen.height/540f);
        GUI.matrix=Matrix4x4.Scale(Vector3.one*scale);
        float bottom=Screen.height/scale-48;
        if(Action(new Rect(18,bottom,90,30),muted?"Activar":"Silenciar")) { muted=!muted; music.mute=chime.mute=muted; }
        if(!playing) {
            Portrait();
            Panel(new Rect(60,48,371,421),"100E26",.89f);
            Panel(new Rect(60,48,4,421),"CA94FF");
            Label(new Rect(91,78,300,24),"V U L P E S     /     P O R T A L",14,"FFBF8F");
            Label(new Rect(86,95,310,78),"KNOT",64,"FFF2E0");
            if(!multiplayer) {
                if(practice) {
                    Panel(new Rect(70,165,350,294),"16102B");
                    Label(new Rect(94,185,299,28),"EXPLORACIÓN   /   SIN GUARDADO",13,"94E9E0",true);
                    if(Action(new Rect(94,230,42,36),"<")) page=page==1?10:page-1;
                    if(Action(new Rect(351,230,42,36),">")) page=page%10+1;
                    Label(new Rect(136,230,215,36),page+" · "+titles[page-1],13,"FFDBA8",true);
                    if(Action(new Rect(94,282,299,40),page==1?"Vulpes + Panda":new[]{"Vulpes + Panda","Vulpes + Pingüino","Pingüino + Panda"}[portrait],true))
                        Play(new GameState{levelId=page,roster=page==1?0:new[]{0,2,1}[portrait]});
                    if(Action(new Rect(94,338,299,32),"Atrás")) practice=false;
                    return;
                }
                Label(new Rect(91,173,330,26),"Dos viajeros. Un solo hilo.",16,"D5BBFA");
                if(Action(new Rect(94,218,299,42),"Jugar en pareja local",true)) Play(new GameState{arches=arches});
                var saved=SavePoint.Read(PlayerPrefs.GetString("knot.v1"));
                if(saved!=null && Action(new Rect(94,266,299,30),"Continuar   /   N"+saved.snapshot.levelId)) Play(saved.snapshot);
                if(Action(new Rect(94,302,146,34),"Partida en línea")) multiplayer=true;
                if(Action(new Rect(247,302,146,34),"Explorar mapas")) practice=true;
                arches=GUI.Toggle(new Rect(94,348,300,22),arches,"  Reaparecer en arcos desde N3");
                Label(new Rect(91,380,325,22),"P1     Flechas    /    Espacio    /    1–4    /    Intro",12,"FFBF8F");
                Label(new Rect(91,404,325,22),"P2     WASD      /    F                /    HJKL  /    G",12,"94E9E0");
            } else if(!waiting) {
                Label(new Rect(92,169,300,25),"Servidor y código de sala",13,"D5BBFA");
                url=GUI.TextField(new Rect(94,200,299,26),url);
                code=GUI.TextField(new Rect(94,232,299,26),code,6);
                if(Action(new Rect(94,270,145,34),"Crear",true)) Open(true,false);
                if(Action(new Rect(248,270,145,34),"Unirse")) Open(false,false);
                if(Action(new Rect(94,312,145,34),"Reabrir")) Open(true,true);
                if(Action(new Rect(248,312,145,34),"Continuar invitado")) Open(false,true);
                if(Action(new Rect(94,358,299,32),"Atrás")) multiplayer=false;
            } else if(Action(new Rect(94,305,299,36),"Cancelar")) { KnotClose(); waiting=false; info=""; }
            Label(new Rect(90,428,336,38),info,12,"FFBE98");
            return;
        }
        Panel(new Rect(18,16,325,62),"110F27",.88f);
        Label(new Rect(30,22,300,22),$"{s.levelId:00}    /    {titles[s.levelId-1]}    {code}",15,"FFEDDF");
        Label(new Rect(30,44,280,20),$"HILO   {s.integrity:0}%        NODOS   {Count(s.nodes)} / {Count(Rules.Mask(s.levelId))}   {(s.shield?"ESCUDO":"")}",11,"E0CBFF");
        Panel(new Rect(34,67,287*s.integrity/100,3),"C382FF");
        if(!practice && (!online || host) && !saving && Action(new Rect(620,16,161,31),"Guardar · "+(safe.snapshot.checkpoint?"arco":"inicio"))) Save();
        if(Action(new Rect(787,16,95,31),"Salir")) Lobby();
        if(!playing) return;
        Panel(new Rect(164,bottom-2,572,34),"110F27",.88f);
        Label(new Rect(164,bottom-2,572,34),info.Length>0?info:Hint(),13,"FFEDDF",true);
        for(int i=0;i<2;i++) for(int k=0;k<Rules.Slots(s.levelId);k++) {
            float remain=s.cooldown[i*4+k];
            float x=i==0?18:748;
            var rect=new Rect(x,bottom-32-25*k,134,23);
            Panel(rect,"110F27",.82f);
            string key=(i==0?"1234":"HJKL")[k].ToString();
            Label(rect,key+"   "+(remain>0?remain.ToString("0.0")+" s":names[Rules.Hero(s.roster,i),k]),12,i==0?"FFBE86":"94E9E0",true);
        }
    }
}
