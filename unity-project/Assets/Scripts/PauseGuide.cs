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
        TextAt(new Rect(x+28,y+10,400,46),singleMode?"Controles · Solitario":"Controles · Dúo",25,Gold,false,true);
        Box(new Rect(x+26,y+64,848,1),Lilac,.25f);
        if(capture>=0) {
            TextAt(new Rect(x,y+180,900,44),"Pulsa una tecla o un botón del ratón",23,Gold,true,true);
            TextAt(new Rect(x,y+228,900,38),"Esc para cancelar",16,Cream,true);
            return;
        }
        if(Button(new Rect(x+734,y+14,138,36),"Volver",true)) { bindingNote=""; controls=false; return; }
        if(Button(new Rect(x+391,y+14,174,36),"Teclado y ratón",!showXbox)) showXbox=false;
        if(Button(new Rect(x+575,y+14,145,36),"Mando",showXbox)) showXbox=true;
        if(!showXbox) { EditBindings(x,y); return; }
        DrawBindings(x,y);
        if(Button(new Rect(x+28,y+400,286,39),"Reaparecer en arcos desde N3   "+(arches?"Sí":"No"))) arches=!arches;
        if(showXbox) {
            for(int i=0;i<(singleMode?1:2);i++) {
                if(Button(new Rect(x+328+i*176,y+400,164,39),"P"+(i+1)+"   Salto   "+XboxButton(i,4))) {
                    useA[i]=!useA[i];
                    PlayerPrefs.SetInt("xbox.jumpA."+i,useA[i]?1:0);
                    PlayerPrefs.Save();
                }
            }
            if(!singleMode && Button(new Rect(x+682,y+400,190,39),"Mando 1   "+(swapPads?"P2":"P1")+"    /    2   "+(swapPads?"P1":"P2"))) {
                swapPads=!swapPads;
                PlayerPrefs.SetInt("xbox.swap",swapPads?1:0);
                PlayerPrefs.Save();
            }
        }
        TextAt(new Rect(x,y+455,900,30),"Habilidades 1 a 4   ·   Se desbloquean en los niveles 1, 3, 6 y 8",13,Lilac,true);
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
                    if(n==FlyKey && !FreeExplore || n==ChangeHero && !GuideSolo) continue;
                    c=n>=PlayerStride && n<MapKey && !GuideSolo?Rose:Mint;
                }
                Cap(a,y+j*38,w,k,c);
                a+=w+5;
            }
        }
    }
    void PadArt(float x,float y)
    {
        void Dot(float a,float b,int r,string c,string text="") {
            Box(new Rect(x+a-r,y+b-r,2*r,2*r),c,1,r);
            if(text!="") TextAt(new Rect(x+a-r,y+b-r,2*r,2*r),text,14,InkBlue,true,true);
        }
        for(int i=-1;i<=1;i+=2) {
            float a=x+i*147;
            Cap(a-29,y-43,58,i<0?"LT":"RT",Lilac);
            Cap(a-43,y-10,86,i<0?"LB":"RB",Mint);
            Tilt(a,y+120,112,230,-i*19,"564D79");
            Tilt(a,y+113,100,219,-i*19,"393256");
        }
        Box(new Rect(x-190,y+12,380,154),"564D79",1,62);
        Box(new Rect(x-188,y+18,376,142),"393256",1,60);
        for(int i=-1;i<=1;i+=2) {
            int a=i<0?-135:64,b=i<0?68:117;
            Dot(a,b,36,InkBlue); Dot(a,b,31,Mint); Dot(a,b,28,"544A77"); Dot(a,b,22,"332957");
            TextAt(new Rect(x+a-20,y+b-16,40,32),i<0?"LS":"RS",14,Cream,true);
            Cap(x+i*34-30,y+46,60,i<0?"Vista":"Menú",Gold);
        }
        Dot(-65,117,37,InkBlue);
        Box(new Rect(x-93,y+108,56,18),Lilac,1,6);
        Box(new Rect(x-74,y+89,18,56),Lilac,1,6);
        Dot(139,69,51,InkBlue);
        Dot(139,39,16,Gold,"Y"); Dot(169,69,16,Rose,"B");
        Dot(139,99,16,Mint,"A"); Dot(109,69,16,"88CBFF","X");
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
            y+=25;
        }
        Row("ACCIÓN","P"+(local+1)+" · "+heroes[GuideHero(local)],duo?"P2 · "+heroes[GuideHero(1)]:"");
        Row("Mover",Movement(0)+(GuideSolo&&!GuidePad?" / "+Movement(1):""),Movement(1));
        Row("Saltar",Bind(0,4),Bind(1,4));
        Row(GuideSolo?"Cambiar héroe":"Altar",GuideSolo&&!GuidePad?KeyLabel(ChangeHero):Bind(0,5),Bind(1,5));
        Row("Apuntar",GuidePad?"RS":"Ratón",GuidePad?"RS":"Ratón");
        if(GuideHero(local)==0 || duo && GuideHero(1)==0)
            Row(GuideSlots<2?"Portal · N3":"Portal",GuideHero(local)!=0?"—":GuidePad?"RT":KeyLabel(PortalKey,true)+" / "+KeyLabel(PortalAlt,true),duo && GuideHero(1)==0?(GuidePad?"RT":KeyLabel(PlayerStride+PortalKey,true)+" / "+KeyLabel(PortalAlt,true)):"—");
        if(FreeExplore) Row("Vuelo",GuidePad?"LT":KeyLabel(FlyKey));
        Row("Mapa / pausa",GuidePad?"Vista / Menú":KeyLabel(MapKey,true)+" / Esc",GuidePad?"Vista / Menú":KeyLabel(MapKey,true)+" / Esc");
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
            var old=GUI.matrix;
            GUI.matrix=AroundHudPoint(old,new Vector2(x+268,y+144),0,.86f);
            PadArt(x+268,y+144);
            GUI.matrix=old;
        } else KeyArt(x+33,y+134);
        GuideRows(x+538,y+75);
        TextAt(new Rect(x+23,y+354,490,31),GuidePad?"LS   Stick izquierdo      /      RS   Stick derecho":"Las teclas de color corresponden a las acciones disponibles.",13,Lilac,true);
    }
    void PauseGuide(float mid)
    {
        float x=mid-450,y=uiHeight/2-240;
        Box(new Rect(0,0,uiWidth,uiHeight),"09061C",.76f);
        Box(new Rect(x,y,900,480),"19152F",.99f,22);
        TextAt(new Rect(x+29,y+10,440,50),lost?"Conexión interrumpida":online?"Partida en curso":"Pausa",29,Gold,false,true);
        TextAt(new Rect(x+392,y+12,327,46),titles[s.levelId-1],19,Cream,true,true);
        Danger(x+732,y+18,s.levelId);
        Box(new Rect(x+26,y+64,848,1),Lilac,.25f);
        DrawBindings(x,y);
        if(!lost && Button(new Rect(x+27,y+395,206,41),"Volver al juego",true)) TogglePause();
        var r=new Rect(x+246,y+395,245,41);
        if(!practice && (!online || host) && !saving && Button(r,"Guardar y salir   ·   "+(safe.snapshot.checkpoint?"Arco":"Inicio"))) Save();
        if(practice && Button(r,"Cambiar de mapa")) { Lobby(); practice=true; }
        AudioButton(x+506,y+400);
        if(!saving && Button(new Rect(x+639,y+395,234,41),"Salir sin guardar")) Lobby();
        TextAt(new Rect(x,y+442,900,26),info.Length>0?info:online?"La partida en línea sigue activa.":"Pulsa una tecla o mueve el stick para cambiar de guía.",12,Lilac,true);
    }
}
