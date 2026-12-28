using UnityEngine;

public partial class KnotGame
{
    static readonly string[] risks={"7EF4C9","A9F092","D4EE78","FFDE70","FFBD65","FF995D","FF7956","FF606B","FC497A","E53E95"};
    static void Tilt(float x,float y,float w,float h,float angle,string color)
    {
        var old=GUI.matrix;
        RotateHud(angle,new Vector2(x,y));
        Box(new Rect(x-w/2,y-h/2,w,h),color,1,h/2);
        GUI.matrix=old;
    }
    static void Face(float x,float y,float size,int n)
    {
        string color=risks[n-1];
        float u=size/32;
        void Mark(float a,float b,float w,float h,float angle,string c) =>
            Tilt(x+a*u,y+b*u,w*u,h*u,angle,c);
        Mark(16,16,32,32,0,InkBlue);
        if(n==10) {
            Mark(16,16,31,31,0,color);
            Mark(16,16,28,28,0,InkBlue);
            Mark(16,14,24,20,0,Cream);
            Mark(16,23,14,10,0,Cream);
            for(int i=-1;i<=1;i+=2) {
                Mark(16+i*5,14,7.5f,8,0,InkBlue);
                Mark(16+i*2.4f,26,1.6f,5,0,InkBlue);
            }
            Mark(16,20,3,4,0,InkBlue);
            return;
        }
        Mark(16,16,28,28,0,color);
        for(int i=-1;i<=1;i+=2) {
            if(n>=8) Mark(16+i*11,6,5,11,-i*28,color);
            Mark(16+i*6,14,4,n<5?6:4,0,InkBlue);
            if(n>=4) Mark(16+i*6,10,9,3,i*(n<6?18:-(n-5)*7),InkBlue);
            if(n<=3) Mark(16+i*9,19,4,2,0,"FF9584");
        }
        if(n==5 || n==9) Mark(16,22,n==5?5:14,7,0,InkBlue);
        else for(int j=-1;j<=1;j++)
            Mark(16+4*j,22+(j==0?0:Mathf.Clamp(n-3,-2,2)),6,2.5f,j*Mathf.Clamp((n-3)*12,-26,30),InkBlue);
    }
    void Danger(float x,float y,int level)
    {
        Face(x,y,34,level);
        TextAt(new Rect(x+41,y,120,34),"Peligro  "+level+"/10",15,risks[level-1],false,true);
    }
    const string Mint="91ECD9", Rose="FFACC6";
    void Cap(float x,float y,float w,string label,string tint)
    {
        Box(new Rect(x,y+3,w,29),InkBlue,1,6);
        Box(new Rect(x,y,w,29),tint,1,6);
        TextAt(new Rect(x,y,w,29),label,13,tint=="40385B"?Lilac:InkBlue,true,true);
    }
    bool showXbox;
    bool GuidePad => playing?usingPad:showXbox;
    bool GuideSolo => playing?solo:singleMode;
    int GuideSlots => playing?Slots:4;
    int GuideHero(int player) => playing?Hero(player):singleMode?soloPortrait:Rules.Hero(selection,player);

    void ControlOptions()
    {
        float x=uiWidth/2-450,y=uiHeight/2-254;
        Box(new Rect(0,0,uiWidth,uiHeight),"09061C",.68f);
        Box(new Rect(x,y,900,508),"19152F",.98f,22);
        TextAt(new Rect(x+28,y+10,400,46),GuideSolo?"Controles · Solitario":"Controles · Dúo",25,Gold,false,true);
        Box(new Rect(x+26,y+64,848,1),Lilac,.25f);
        if(padSlot>=0) { PadSettings(x,y); return; }
        if(capture>=0) {
            string action=capture<MapKey?"Jugador "+(1+capture/PlayerStride)+"   ·   "+actionLabels[capture%PlayerStride]:actionLabels[11+capture-MapKey];
            TextAt(new Rect(x,y+82,900,38),action+"   ·   "+KeyLabel(capture),18,Gold,true,true);
            DesktopPicture(new Rect(x+54,y+122,792,264));
            TextAt(new Rect(x,y+392,900,38),"Haz clic en la imagen o pulsa una tecla o botón del ratón",18,Cream,true,true);
            TextAt(new Rect(x,y+433,900,35),"Dorado: asignación actual     ·     R4 y R5: botones laterales     ·     Esc para cancelar",14,Lilac,true);
            return;
        }
        if(Button(new Rect(x+734,y+14,138,36),"Volver",true)) { bindingNote=""; controls=false; return; }
        if(Button(new Rect(x+391,y+14,174,36),"Teclado y ratón",!showXbox)) showXbox=false;
        if(Button(new Rect(x+575,y+14,145,36),"Mando",showXbox)) showXbox=true;
        if(!showXbox) { EditBindings(x,y); return; }
        PadSettings(x,y);
    }
    void KeyArt(float x,float y)
    {
        Box(new Rect(x-10,y-12,490,207),"292142",1,16);
        string[] rows={"Esc 1 2 3 4 5 6 7 8 9 0 - +","Tab Q W E R T Y U I O P","May A S D F G H J K L Intro","Shift Z X C V B N M , . Ar","Ctrl Alt Espacio Iz Ab De"};
        for(int j=0;j<rows.Length;j++) {
            float a=x;
            foreach(string k in rows[j].Split(' ')) {
                float w=k switch {"Esc"=>46,"Tab"=>56,"May"=>65,"Intro"=>80,"Shift"=>82,"Espacio"=>215,"Ctrl" or "Alt"=>50,_=>30};
                if(k=="Ar" || k=="Iz") a=x+(k=="Ar"?401:366);
                string c=k=="Esc" || k==KeyLabel(MapKey)?Gold:"40385B";
                for(int n=0;n<bindings.Length;n++) {
                    if(KeyLabel(n)!=k && KeyLabel(n,true)!=k || n==MapKey) continue;
                    if(n>=PlayerStride && n<MapKey && (online || GuideSolo && (n<17 || n>20))) continue;
                    if(n<22 && n%PlayerStride<4 && n%PlayerStride>=GuideSlots) continue;
                    if(GuideSolo && n==5) continue;
                    if(n==FlyKey && !FreeExplore || n==ChangeHero && !GuideSolo) continue;
                    c=n>=PlayerStride && n<MapKey && !GuideSolo?Rose:Mint;
                }
                Cap(a,y+j*38,w,k,c);
                a+=w+5;
            }
        }
    }
    void GuideRows(float x,float y)
    {
        bool duo=!GuideSolo && !online;
        int local=online && !host?1:0;
        string Bind(int i,int k)=>GuidePad?XboxButton(i,k):KeyLabel(i*PlayerStride+k);
        string Movement(int i)=>GuidePad?"LS / cruz":KeyLabel(i*PlayerStride+6,true)+" "+KeyLabel(i*PlayerStride+7,true)+" "+KeyLabel(i*PlayerStride+8,true)+" "+KeyLabel(i*PlayerStride+9,true);
        void Row(string label,string one,string two="") {
            TextAt(new Rect(x,y,150,25),label,13,Cream);
            TextAt(new Rect(x+149,y,duo?92:184,25),one,13,Mint,true);
            if(duo) TextAt(new Rect(x+241,y,92,25),two,13,Rose,true);
            y+=FreeExplore?23:25;
        }
        Row("ACCIÓN","P"+(local+1)+" · "+heroes[GuideHero(local)],duo?"P2 · "+heroes[GuideHero(1)]:"");
        Row("Mover",GuideSolo&&!GuidePad?Movement(soloMovement):Movement(0),Movement(1));
        Row("Saltar",Bind(0,4),Bind(1,4));
        Row(GuideSolo || playing && ChaseVisible?"Cambiar héroe":"Altar",GuideSolo&&!GuidePad?KeyLabel(ChangeHero):Bind(0,5),Bind(1,5));
        Row("Apuntar",GuidePad?"RS":GuideSolo?Movement(1-soloMovement)+" / Ratón":"Ratón",GuidePad?"RS":"Ratón");
        if(GuideHero(local)==0 || duo && GuideHero(1)==0)
            Row(GuideSlots<2?"Portal · N3":"Portal",GuideHero(local)!=0?"—":GuidePad?XboxButton(0,PadPortal):KeyLabel(PortalKey,true)+" / "+KeyLabel(PortalAlt,true),duo && GuideHero(1)==0?(GuidePad?XboxButton(1,PadPortal):KeyLabel(PlayerStride+PortalKey,true)+" / "+KeyLabel(PortalAlt,true)):"—");
        if(FreeExplore) Row("Vuelo",GuidePad?XboxButton(0,PadFlight)+" + "+XboxButton(0,5):KeyLabel(FlyKey));
        Row("Mapa / pausa",GuidePad?XboxButton(0,PadMap)+" / Menú":KeyLabel(MapKey,true)+" / Esc",GuidePad?XboxButton(1,PadMap)+" / Menú":KeyLabel(MapKey,true)+" / Esc");
        y+=6;
        for(int k=0;k<4;k++) {
            string label=duo?(k==0?"Ataque básico":k==3?"Especial":"Habilidad "+(k+1)):names[GuideHero(local),k];
            if(k>=GuideSlots) label+=" · N"+unlock[k];
            Row(label,Bind(0,k),Bind(1,k));
        }
    }
    void DrawBindings(float x,float y)
    {
        TextAt(new Rect(x+21,y+73,490,30),GuidePad?"MANDO   /   XBOX":"TECLADO   /   RATÓN",14,Gold,true,true);
        if(GuidePad) {
            PadPicture(new Rect(x+96,y+128,336,224),0,false);
        } else KeyArt(x+33,y+134);
        GuideRows(x+538,y+75);
        TextAt(new Rect(x+23,y+354,490,31),GuidePad?"LS   Stick izquierdo      /      RS   Stick derecho":"Las teclas de color corresponden a las acciones disponibles.",13,Lilac,true);
    }
    void PauseGuide(float mid)
    {
        if(controls) { ControlOptions(); return; }
        float x=mid-450,y=uiHeight/2-240;
        Box(new Rect(0,0,uiWidth,uiHeight),"09061C",.76f);
        Box(new Rect(x,y,900,480),"19152F",.99f,22);
        TextAt(new Rect(x+29,y+10,440,50),lost?"Conexión interrumpida":online?"Partida en curso":"Pausa",29,Gold,false,true);
        TextAt(new Rect(x+392,y+12,327,46),titles[s.levelId-1],19,Cream,true,true);
        if(!lost && Button(new Rect(x+735,y+14,138,36),"Editar controles")) {
            controls=true; showXbox=usingPad;
        }
        Box(new Rect(x+26,y+64,848,1),Lilac,.25f);
        DrawBindings(x,y);
        if(!lost && Button(new Rect(x+27,y+395,206,41),"Volver al juego",true)) TogglePause();
        var r=new Rect(x+246,y+395,245,41);
        if(!practice && (!online || host) && !saving && Button(r,"Guardar y salir   ·   "+(safe.snapshot.arena?"Sala del jefe":safe.snapshot.checkpoint?"Arco":"Inicio"))) Save();
        if(practice && Button(r,"Cambiar de mapa")) { Lobby(); practice=true; }
        AudioButton(x+506,y+400);
        if(!saving && Button(new Rect(x+639,y+395,234,41),"Salir sin guardar")) Lobby();
        TextAt(new Rect(x,y+442,900,26),info.Length>0?info:online?"La partida en línea sigue activa.":"Pulsa una tecla o mueve el stick para cambiar de guía.",12,Lilac,true);
    }
}
