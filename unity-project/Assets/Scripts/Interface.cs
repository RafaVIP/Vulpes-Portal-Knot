using UnityEngine;
using UnityEngine.InputSystem;

public partial class KnotGame
{
    bool multiplayer, practice, paused, controls;
    int page=1, portrait, selection, picker;
    bool choosing;
    int soloPortrait;
    bool PickingPair => (MenuId==8 && !singleMode) || choosing || (multiplayer && !waiting);
    void ChoosePair() {
        choosing=true; picker=0; SelectHero(Rules.Hero(selection,0));
    }
    void Assign(int hero) {
        SelectHero(hero);
        if(!PickingPair) {
            if(MenuId==8) soloPortrait=hero;
            return;
        }
        int other=Rules.Hero(selection,1-picker);
        if(other==hero) other=Rules.Hero(selection,picker);
        selection=picker==0?Rules.Pair(hero,other):Rules.Pair(other,hero);
    }
    float uiWidth, uiHeight, switched;
    Font display;
    Texture2D veil, orbit;
    SavePoint localSave;
    const string Gold="FFDA97", Cream="FFF2DF", InkBlue="110F27", Lilac="DAC2FF";
    static readonly string[] accents={"DAB5FF","FFAEC2","88EDFF"};
    static readonly string[] roles={"Zorro interdimensional","Guardiana del bambú","Viajero de escarcha"};
    static readonly string[,] names={
        {"Coletazo astral","Portales gemelos","Portal espejo","Láser dimensional"},
        {"Espada de bambú","Tónico de burbujas","Torbellino floral","Berserker"},
        {"Bloque de hielo","Estela gélida","Salto alado","Muñeco de nieve"}
    };
    void InitInterface()
    {
        duo[0]=cast[0].texture;
        duo[1]=Resources.Load<Texture2D>("PandaDuo");
        duo[2]=Resources.Load<Texture2D>("PenguinDuo");
        display=Resources.Load<Font>("LiberationSerif-Regular");
        veil=Paint(128,2,(x,y)=>new Color(.047f,.031f,.12f,Mathf.SmoothStep(.98f,0,x/127f))).texture;
        orbit=Effect(512,512,(x,y)=>{
            var p=new Vector2(x-255.5f,y-255.5f);
            float r=p.magnitude, a=Mathf.Atan2(p.y,p.x);
            float alpha=Mathf.Max(Mathf.Clamp01(1.5f-Mathf.Abs(r-240)),.65f*Mathf.Clamp01(1.5f-Mathf.Abs(r-232)));
            if(r>222 && r<230 && Mathf.Cos(a*72)>.91f) alpha=.72f;
            if(Mathf.Abs(r-240)+Mathf.Abs(Mathf.Sin(a*6))*28<11) alpha=1;
            return new Color(1,.84f,.6f,alpha);
        }).texture;
        veil.filterMode=FilterMode.Bilinear;
    }
    static Texture2D hudDisc,hudGem;
    static void Box(Rect r,string color,float opacity=1,float radius=0)
    {
        var c=Ink(color); c.a=opacity;
        bool disc=r.width==r.height && radius>=r.width*.5f && hudDisc;
        GUI.DrawTexture(r,disc?hudDisc:Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,c,0,disc?0:radius);
    }
    // Apply local transforms before the screen scale, including nested icon details.
    public static Matrix4x4 AroundHudPoint(Matrix4x4 parent,Vector2 pivot,float angle,float scale=1)
    {
        var local=Matrix4x4.TRS(pivot,Quaternion.Euler(0,0,angle),new Vector3(scale,scale,1));
        return parent*local*Matrix4x4.Translate(-pivot);
    }
    static void RotateHud(float angle,Vector2 pivot)
    {
        GUI.matrix=AroundHudPoint(GUI.matrix,pivot,angle);
    }
    static void Jewel(float x,float y,float size,string color)
    {
        float half=size*.707107f;
        GUI.DrawTexture(new Rect(x-half,y-half,2*half,2*half),hudGem,
            ScaleMode.StretchToFill,true,0,Ink(color),0,0);
    }
    void TextAt(Rect r,string text,int size,string color=Cream,bool center=false,bool title=false)
    {
        var style=new GUIStyle(GUI.skin.label){fontSize=size,font=title?display:GUI.skin.font,
            alignment=center?TextAnchor.MiddleCenter:TextAnchor.MiddleLeft,padding=new RectOffset(),wordWrap=true};
        style.normal.textColor=Ink(color);
        GUI.Label(r,text,style);
    }
    bool Button(Rect r,string text,bool primary=false)
    {
        bool over=r.Contains(Event.current.mousePosition);
        var draw=r; if(over) draw.y-=1;
        Box(draw,over?Cream:primary?Gold:"8B76A7",primary?1:.7f,9);
        if(!primary) Box(new Rect(draw.x+1,draw.y+1,draw.width-2,draw.height-2),over?"483260":"221D3B",1,8);
        if(primary) {
            Jewel(draw.x+19,draw.center.y,6,"945337");
            Jewel(draw.xMax-19,draw.center.y,6,"945337");
        }
        TextAt(draw,text,primary?16:13,primary?"351932":Cream,true);
        if(!Accept(r) && !GUI.Button(r,GUIContent.none,GUIStyle.none)) return false;
        Tone(1.18f); GUI.FocusControl(null); return true;
    }
    void SelectHero(int hero)
    {
        previewSlot=-1; portrait=hero; switched=Time.unscaledTime; Tone(1.2f+hero*.2f);
    }
    readonly Texture2D[] duo=new Texture2D[3];
    // Shoulder contact point measured from the back edge of each transparent sprite.
    // Face the pair inward so the tail and the trailing cloth stay on the outside.
    public static Rect PairPortrait(int hero,int slot,float x,float foot,float height,float aspect,out bool flip)
    {
        flip=slot==1;
        float h=height*(hero==2?.92f:1);
        float w=h*aspect;
        float overlap=hero==0?.14f:.09f;
        return new Rect(x-w*(flip?overlap:1-overlap),foot-h,w,h);
    }
    void DrawPair(float x,float foot,float height)
    {
        for(int i=0;i<2;i++) {
            int hero=Rules.Hero(selection,i);
            var image=duo[hero];
            var area=PairPortrait(hero,i,x,foot,height,(float)image.width/image.height,out bool flip);
            IdlePortrait(hero,image,area,flip,i,true);
        }
    }
    void Gallery()
    {
        if(MenuId==8) {
            int active=singleMode?soloPortrait:Rules.Hero(selection,picker);
            if(portrait!=active) SelectHero(active);
        }
        float x=uiWidth*.716f, y=uiHeight/2-79, t=Time.unscaledTime;
        float size=Mathf.Min(uiWidth*.425f,uiHeight*.60f);
        var ring=new Rect(x-size/2,y-size/2,size,size);
        GUI.color=new Color(.86f,.53f,1,.78f);
        GUI.DrawTexture(ring,halo.texture);
        var m=GUI.matrix;
        RotateHud(t*3,new Vector2(x,y));
        GUI.color=new Color(1,1,1,.72f);
        GUI.DrawTexture(ring,orbit);
        GUI.matrix=m; GUI.color=Color.white;
        float h=size*(.785f-.06f*Mathf.Exp(-10*(t-switched)));
        float foot=y+size*.39f;
        if(Previewing) Demonstrate(x,foot,h);
        if(PickingPair) {
            if(!Previewing) DrawPair(x,foot+2,h*1.05f);
            Box(new Rect(x-149,foot,298,57),InkBlue,.93f,22);
            Jewel(x,foot+27,7,Gold);
            for(int i=0;i<2;i++) {
                int hero=Rules.Hero(selection,i);
                float cx=x+(i==0?-75:75);
                var panel=new Rect(cx-72,foot+3,144,51);
                bool hover=panel.Contains(Event.current.mousePosition);
                if(picker==i || hover) Box(panel,picker==i?"573E65":"39304F",.9f,18);
                if(GUI.Button(panel,GUIContent.none,GUIStyle.none)) {
                    picker=i;
                    SelectHero(hero);
                }
                TextAt(new Rect(cx-69,foot+1,138,32),"P"+(i+1)+" · "+heroes[hero],18,picker==i?Gold:Cream,true,true);
                TextAt(new Rect(cx-69,foot+29,138,21),roles[hero],11,accents[hero],true);
            }
        } else {
            if(!Previewing) IdlePortrait(portrait,cast[portrait].texture,new Rect(x-h/2,y-h/2,h,h),false,0,false);
            Box(new Rect(x-121,foot,242,57),InkBlue,.88f,22);
            TextAt(new Rect(x-110,foot,220,34),heroes[portrait],26,Gold,true,true);
            TextAt(new Rect(x-112,foot+29,224,22),roles[portrait],12,accents[portrait],true);
        }
        for(int i=0;i<3;i++) {
            var r=new Rect(x-82+i*58,foot+78,48,48);
            bool hot=portrait==i || r.Contains(Event.current.mousePosition);
            Box(r,hot?Gold:"796886",1,24);
            Box(new Rect(r.x+2,r.y+2,44,44),InkBlue,1,22);
            GUI.DrawTexture(new Rect(r.x+5,r.y+4,38,39),cast[i].texture,ScaleMode.ScaleToFit);
            if(Accept(r) || GUI.Button(r,GUIContent.none,GUIStyle.none)) Assign(i);
            int id=PickingPair?(Rules.Hero(selection,0)==i?1:Rules.Hero(selection,1)==i?2:0):portrait==i?1:0;
            if(id>0) {
                var badge=new Rect(r.x+9,r.y-11,30,17);
                Box(badge,id==1?Gold:"9AE8FE",1,8);
                TextAt(badge,"P"+id,11,InkBlue,true);
            }
        }
        Guide(x,foot+155);
    }
    bool comparing,apothecary;
    readonly Sprite[] phials=new Sprite[3];
    static readonly string[] elixirNames={"Savia del Alba","Viento cautivo","Pulso de la Forja"};
    static readonly string[] elixirTints={"FF779A","65EFD5","FFBE64"};
    static readonly string[] elixirGifts={"+1 corazón máximo","+10 % de movimiento","+10 % de velocidad de ataque"};
    static readonly string[] elixirTales={
        "La Primera Raíz dio su sangre a las semillas. Cada gota guarda un latido que aún no ha nacido.",
        "El Ave del Vacío abrió las alas antes de que hubiera aire. Su aliento aún busca una salida del cristal.",
        "El Herrero de Estrellas templó el tiempo en su yunque. Dos golpes juntos hacen vibrar este frasco."
    };
    Sprite Brew(int id)
    {
        Color glow=Ink(elixirTints[id]),gold=Ink("FFD18C"),glass=Ink("DBE7FF");
        return Effect(256,256,(x,y)=>{
            float u=(x-128)/128f,v=(y-144)/128f,a=Mathf.Abs(u);
            if(a<.14f && y<35 && y>7) return Color.Lerp(gold,Ink("77402E"),a*5);
            if(a<.235f && (y>=30 && y<=43 || y>=57 && y<=66))
                return y%13<3?Color.white:Color.Lerp(gold,Ink("A66031"),a*3);
            float d=id switch {
                0=>Mathf.Sqrt(u*u+v*v),
                1=>Mathf.Abs(u)*1.15f+Mathf.Abs(v)*.82f,
                _=>Mathf.Max(a*1.1f-v*.42f,Mathf.Abs(v))
            };
            if(y>=43 && y<144 && a<.174f)d=Mathf.Min(d,.42f+a);
            if(d>.61f) return Color.clear;
            if(d>.55f) return Color.Lerp(glass,gold,Mathf.Abs(u+v));
            if((u+.27f)*(u+.27f)+(v+.23f)*(v+.23f)<.002f || a<.04f && v>.29f && v<.37f) return Color.white;
            if(Mathf.Abs(u)+Mathf.Abs(v-.12f)*.67f<.135f)
                return a+Mathf.Abs(v-.12f)*.67f<.076f?Color.white:gold;
            float liquid=v+.115f+Mathf.Sin(11*u)*.028f;
            if(liquid<0) return new Color(.39f,.53f,.8f,.48f);
            if(liquid<.028f) return Color.white;
            return Color.Lerp(glow,Ink("231540"),Mathf.Clamp01(d*1.35f+u*.38f));
        });
    }
    void DrawElixirs()
    {
        float mid=uiWidth/2,top=(uiHeight-536)/2;
        Box(new Rect(0,0,uiWidth,uiHeight),InkBlue,.96f);
        TextAt(new Rect(mid-320,top,640,46),"Elixires primordiales",32,Gold,true,true);
        TextAt(new Rect(mid-420,top+54,840,24),"Entre los pergaminos del refugio de Messifer sobrevivieron tres recetas de los seres primigenios.",15,Cream,true);
        TextAt(new Rect(mid-420,top+80,840,24),"La última lleva una advertencia escrita antes de su despertar. «Si cae un pilar, hasta el tiempo sangrará».",14,Lilac,true);
        for(int i=0;i<3;i++) {
            float x=mid+(i-1)*281,y=top+126;
            string tint=elixirTints[i];
            Box(new Rect(x-133,y,266,337),"292144",.96f,18);
            if(!phials[i]) phials[i]=Brew(i);
            float bob=3*Mathf.Sin(Time.unscaledTime*1.8f+i*2);
            GUI.color=Ink(tint)*new Color(1,1,1,.34f);
            Stamp(halo,x,y+70,154,154);
            GUI.color=Color.white;
            Stamp(phials[i],x,y+72+bob,123,123);
            TextAt(new Rect(x-130,y+135,260,31),elixirNames[i],22,Cream,true,true);
            TextAt(new Rect(x-130,y+171,260,23),elixirGifts[i],15,tint,true);
            TextAt(new Rect(x-113,y+204,226,80),elixirTales[i],14,Lilac,true);
            Jewel(x,y+294,4,Gold);
            TextAt(new Rect(x-125,y+303,250,24),"SELLO CERRADO",12,Gold,true);
        }
        if(Button(new Rect(mid-94,top+484,188,39),"Volver",true)) apothecary=false;
    }
    void StatLine(float x,float y,string label,string value,float amount,float maximum,string tint)
    {
        TextAt(new Rect(x,y,126,20),label,13,Cream);
        TextAt(new Rect(x+128,y,94,20),value,13,tint,true);
        float width=216*Mathf.Clamp01(amount/maximum);
        Box(new Rect(x,y+23,216,7),"46395D",1,3.5f);
        if(width>0) Box(new Rect(x,y+23,width,7),tint,1,Mathf.Min(3.5f,width/2));
    }
    void CompareHeroes()
    {
        float mid=uiWidth/2,top=(uiHeight-536)/2;
        Box(new Rect(0,0,uiWidth,uiHeight),InkBlue,.91f);
        TextAt(new Rect(mid-240,top,480,46),"Estadísticas",32,Gold,true,true);
        TextAt(new Rect(mid-370,top+45,740,22),"Escalas comunes por fila   ·   La barra completa indica el valor máximo entre los tres.",13,Lilac,true);
        for(int i=0;i<3;i++) {
            var stats=HeroStats.For(i);
            float cx=mid+(i-1)*286, y=top+82, x=cx-108;
            string tint=accents[i];
            Box(new Rect(cx-134,y,268,383),tint,.53f,22);
            Box(new Rect(cx-133,y+1,266,381),"1D1634",1,21);
            GUI.DrawTexture(new Rect(cx-43,y+7,86,86),cast[i].texture,ScaleMode.ScaleToFit);
            TextAt(new Rect(cx-123,y+91,246,29),heroes[i],23,tint,true,true);
            TextAt(new Rect(cx-124,y+119,248,21),roles[i],12,Lilac,true);
            float speed=tuning.speed*stats.speedFactor, jump=tuning.jump*stats.jumpFactor;
            TextAt(new Rect(x,y+147,100,21),"Salud",13,Cream);
            for(int n=0;n<stats.hearts;n++)
                Stamp(heart,x+206-21*n,y+157,20,20);
            StatLine(x,y+177,"Marcha",speed.ToString("0.0#")+" m/s",speed,tuning.speed*HeroStats.For(0).speedFactor,tint);
            StatLine(x,y+218,"Daño básico",stats.damage+" por golpe",stats.damage,HeroStats.For(1).damage,tint);
            StatLine(x,y+259,"Impulso de salto",jump.ToString("0.0")+" m/s",jump,tuning.jump*HeroStats.For(2).jumpFactor,tint);
            StatLine(x,y+300,"Alcance básico",stats.reach.ToString("0.00")+" m",stats.reach,HeroStats.For(2).reach,tint);
            string trait=i==0?"Portales  ·  Un cruce por pareja":i==1?"Berserker  ·  5 s + 2 s por baja":
                $"Dash  ·  {HeroStats.DashSpeed:0} m/s durante {HeroStats.DashSeconds:0.0} s";
            Box(new Rect(x-5,y+343,226,27),InkBlue,.7f,12);
            TextAt(new Rect(x-5,y+343,226,27),trait,12,tint,true);
        }
        if(Button(new Rect(mid-94,top+484,188,39),"Volver",true)) comparing=false;
    }
    void Menu()
    {
        if(reading) { DrawBook(); return; }
        if(fieldGuide) { DrawFieldGuide(); return; }
        if(apothecary) { DrawElixirs(); return; }
        if(comparing) { CompareHeroes(); return; }
        if(controls) { ControlOptions(); return; }
        GUI.DrawTexture(new Rect(0,0,uiWidth*.75f,uiHeight),veil);
        Gallery();
        float x=uiWidth*.077f, y=uiHeight*.5f-219, w=302;
        TextAt(new Rect(x,y,w,24),"V U L P E S     P O R T A L",14,Gold,true);
        TextAt(new Rect(x,y+12,w,105),"KNOT",91,Cream,true,true);
        Box(new Rect(x+6,y+117,w-12,1),Gold,.5f);
        Jewel(x+w/2,y+117,11,Gold); Jewel(x+w/2,y+117,6,InkBlue);
        y+=139;
        if(choosing) {
            TextAt(new Rect(x,y,w,35),"Elige tu dúo",24,Cream,true,true);
            PickButtons(x,y+48);
            TextAt(new Rect(x,y+101,w,45),"Selecciona P1 o P2 y pulsa un retrato. Al elegir el del otro jugador, intercambian personajes.",13,Lilac,true);
            if(Button(new Rect(x,y+160,w,44),practice?"Explorar en dúo":"Comenzar aventura",true))
                Play(practice?ExplorationStart(page,selection,arches):new GameState{levelId=page,arches=arches,roster=selection});
            if(Button(new Rect(x,y+217,w,35),"Volver")) choosing=false;
        } else if(multiplayer) OnlineMenu(x,y);
        else if(practice) {
            TextAt(new Rect(x,y,w,24),"EXPLORACIÓN   /   SIN GUARDADO",12,Lilac,true);
            if(Button(new Rect(x,y+38,42,45),"<")) page=CycleMap(page,-1);
            if(Button(new Rect(x+w-42,y+38,42,45),">")) page=CycleMap(page,1);
            TextAt(new Rect(x+47,y+24,208,26),page==SecretMap?"NIVEL SECRETO":$"NIVEL  {page:00}",12,Gold,true);
            TextAt(new Rect(x+44,y+46,214,48),page==SecretMap?"La última página":titles[page-1],19,Cream,true,true);
            Danger(x+80,y+95,Mathf.Min(page,10));
            if(Button(new Rect(x,y+135,w,41),"Explorar en dúo")) ChoosePair();
            if(Button(new Rect(x,y+184,w,37),"Explorar en solitario   ·   "+heroes[portrait])) StartSolo();
            if(Button(new Rect(x,y+229,182,32),page==SecretMap?"Primer nivel":"Nivel secreto",true))
                page=page==SecretMap?1:SecretMap;
            if(Button(new Rect(x+190,y+229,w-190,32),"Volver")) practice=false;
        } else {
            ModeBar(new Rect(x,y-2,w,36));
            y+=43;
            if(Button(new Rect(x,y,w,47),singleMode?"Jugar solitario":"Jugar en dúo",true)) LaunchCampaign();
            y+=56;
            var resume=singleMode?singleSave:localSave;
            if(resume!=null) {
                if(Button(new Rect(x,y,w,36),"Continuar   ·   "+titles[resume.snapshot.levelId-1])) LaunchCampaign(resume);
                y+=44;
            }
            if(Button(new Rect(x,y,147,39),"Partida en línea")) { multiplayer=true; picker=0; SelectHero(Rules.Hero(selection,0)); }
            if(Button(new Rect(x+155,y,147,39),"Explorar mapas")) practice=true;
            if(Button(new Rect(x,y+48,w,36),"Controles y opciones")) { controls=true; showXbox=usingPad; }
            TextAt(new Rect(x,y+92,w,35),info.Length>0?info:singleMode?"Viajas con "+heroes[portrait]+"   ·   Cambia de héroe en partida":usingPad?"LB / RB   Jugador    ·    X / Y   Personaje":"Elige P1 o P2 por su nombre y pulsa un retrato.",12,Gold,true);
        }
        AudioButton(20,uiHeight-45);
        if(!waiting && Button(new Rect(140,uiHeight-45,143,30),"Estadísticas")) comparing=true;
        if(MenuId==8 && Button(new Rect(294,uiHeight-45,119,30),"Bestiario")) OpenGuide();
        if(MenuId==8 && Button(new Rect(424,uiHeight-45,108,30),"Elixires")) apothecary=true;
    }
    void AudioButton(float x,float y)
    {
        int volume=Mathf.RoundToInt(AudioListener.volume*100);
        int change=0;
        if(Button(new Rect(x,y,29,30),"")) change=-10;
        Box(new Rect(x+9,y+14,11,2),Cream,1,1);
        if(Button(new Rect(x+31,y,53,30),muted?"Mute":volume+"%")) {
            muted=!muted; music.mute=chime.mute=muted;
        }
        if(Button(new Rect(x+86,y,29,30),"+")) change=10;
        if(change!=0) {
            muted=music.mute=chime.mute=false;
            AudioListener.volume=Mathf.Clamp(volume+change,0,100)*.01f;
            PlayerPrefs.SetFloat("knot.volume",AudioListener.volume);
            PlayerPrefs.Save();
        }
    }
    void PickButtons(float x,float y)
    {
        for(int i=0;i<2;i++) if(Button(new Rect(x+155*i,y,147,38),"P"+(i+1)+"   "+heroes[Rules.Hero(selection,i)],picker==i)) {
            picker=i; SelectHero(Rules.Hero(selection,i));
        }
    }
    void OnlineMenu(float x,float y)
    {
        if(!waiting) {
            if(!serverMode) {
                PickButtons(x,y);
                if(Button(new Rect(x,y+49,302,42),"Crear invitación",true)) OpenDirect(true);
                if(Button(new Rect(x,y+99,302,37),"Unirme con un enlace")) OpenDirect(false);
                if(localSave!=null && Button(new Rect(x,y+144,302,34),"Invitar desde mi partida guardada")) OpenDirect(true,true);
                if(Button(new Rect(x,y+188,147,34),"Servidor local")) { serverMode=true; info=""; }
                if(Button(new Rect(x+155,y+188,147,34),"Volver")) { multiplayer=false; info=""; }
                TextAt(new Rect(x,y+228,302,54),info.Length>0?info:"P1 elige el dúo e invita. P2 devuelve su enlace de respuesta.",13,Gold,true);
                return;
            }
            TextAt(new Rect(x,y,302,22),"Servidor",13,Gold);
            url=GUI.TextField(new Rect(x,y+23,302,27),url);
            TextAt(new Rect(x,y+56,302,22),"Código de sala",13,Gold);
            code=GUI.TextField(new Rect(x,y+79,302,27),code,6);
            if(Button(new Rect(x,y+117,147,38),"Crear",true)) Open(true,false);
            if(Button(new Rect(x+155,y+117,147,38),"Unirse")) Open(false,false);
            if(Button(new Rect(x,y+163,147,34),"Reabrir")) Open(true,true);
            if(Button(new Rect(x+155,y+163,147,34),"Volver a unirse")) Open(false,true);
            if(Button(new Rect(x,y+205,302,34),"Volver")) { serverMode=false; info=""; }
        } else {
            if(direct) return;
            TextAt(new Rect(x,y+30,302,80),code,36,Gold,true,true);
            if(Button(new Rect(x,y+154,302,40),"Cancelar")) { KnotClose(); waiting=false; info=""; }
        }
        TextAt(new Rect(x,y+243,302,42),info,13,Gold,true);
    }
    void OnGUI()
    {
        float scale=Mathf.Min(Screen.width/960f,Screen.height/560f);
        uiWidth=Screen.width/scale; uiHeight=Screen.height/scale;
        GUI.matrix=Matrix4x4.Scale(Vector3.one*scale);
        BeginNavigation();
        if(playing && s.campaignComplete) { Finale(); return; }
        if(playing && ChaseVisible) { ChaseView(); if(paused || lost) PauseGuide(uiWidth/2); PadFocus(); return; }
        if(playing) { ShowStuns(); SnowOverlay(); Hud(); if(!paused && !lost) Feedback(); } else Menu();
        PadFocus();
    }
}
