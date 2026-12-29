using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public partial class KnotGame
{
    // Indexed by the same F-number as the animation sheets, not by spawn order.
    static readonly string[] notes={
        "Se lanza en línea recta. Salta cuando incline el cuerpo y deja que pase de largo.",
        "Oscila sobre la ruta y arroja una esfera. Aléjate del punto de impacto antes de que estalle.",
        "Levanta el mazo y golpea el suelo frente a sus pies. Acércate por la espalda.",
        "Su cirio derrama veneno. Espera a que se disipe el charco antes de aterrizar.",
        "Se deja caer en diagonal desde el vapor. Cambia de dirección cuando pliegue las alas.",
        "Desciende hasta rozar el suelo y barre la plataforma. Salta por encima de su trayectoria.",
        "Concentra electricidad y descarga un rayo recto. Cambia de altura durante la carga.",
        "Una ráfaga te aparta sin quitarte vida. Mantén espacio entre tus pies y el borde.",
        "Recorre el riel con la broca por delante. Salta cuando pase bajo tu posición.",
        "Su coraza resiste varios golpes. Lanza dos rocas seguidas, así que espera la segunda antes de avanzar.",
        "Cruza el tramo y vuelve por el mismo camino. Reserva espacio para esquivar el regreso.",
        "El martillo levanta una onda a ras de suelo. Salta al caer la cabeza del martillo.",
        "Espera inmóvil y se abre para morder. Retrocede cuando se desplieguen los pétalos.",
        "Flota hasta quedar cerca y estalla a su alrededor. Sal del radio antes de que se abra.",
        "Extiende la vid de lado y la recoge. Ataca durante la retirada del látigo.",
        "Escupe una semilla que rebota en las superficies. Vigila dónde caerá después del primer bote.",
        "Patina de un extremo a otro. Deja libre su carril mientras cruza.",
        "Proyecta un haz estrecho a la altura del cuerpo. Salta sobre la línea de luz.",
        "Hace caer tres columnas de hielo sobre tu posición. Sigue avanzando cuando se forme la primera.",
        "Arrastra al grupo hacia el borde con ráfagas sucesivas. Avanza entre pulsos.",
        "Dispara un virote rápido que también empuja. Evita recibirlo al borde de un salto.",
        "Su pulso acelera a los aliados en un radio de 18 m. Atácalo a distancia para romper la formación.",
        "El escudo bloquea los impactos frontales. Esquiva la carga y golpea por detrás.",
        "Desata un remolino que aleja a los intrusos. Aterriza lejos del borde.",
        "Sigue tu movimiento desde arriba. Cambia de dirección justo antes de que suelte el ancla.",
        "Dispara dos veces a distinta altura. Deja pasar ambos disparos antes de acercarte.",
        "El arpón vuelve al lanzador y te arrastra si te alcanza. Sal de su línea de tiro.",
        "Suelta un barril que rueda por el terreno. Salta sobre él y busca una plataforma segura.",
        "Envía ondas concéntricas desde la campana. Calcula el intervalo entre anillos.",
        "Golpea donde estabas al iniciar la carga. Muévete en cuanto grabe tu posición.",
        "Une dos puntos con un arco eléctrico. Evita cruzar entre sus extremos.",
        "Dos péndulos se cruzan bajo su soporte. Pasa cuando se abran hacia los lados.",
        "Acorta distancias con un salto y ataca al caer. Evita quedarte frente al filo.",
        "Su esfera sube y baja en pleno vuelo. Espera a ver la curva antes de saltar.",
        "Abre un cono de sombra frente a su corona. Ponte a su espalda durante la descarga.",
        "Contrae un anillo que atrae hacia el centro. Conserva impulso para escapar.",
        "Libera una nube tóxica al morir. Da el último golpe a distancia y espera antes de cruzar.",
        "Dispara a la vez en cuatro direcciones. Busca un hueco en diagonal.",
        "Levanta dos barreras temporales. No te dejes encerrar entre ellas.",
        "Su mezcla vuelve resbaladizo el suelo. Evita aterrizar en el charco violeta.",
        "Su rayo cambia de dirección al rebotar. Comprueba el segundo tramo antes de moverte.",
        "Cuatro cuchillas giran a su alrededor. Espera una abertura en la órbita.",
        "Imita tu último salto. Engáñalo con un salto corto y apártate del aterrizaje.",
        "Traza una zona y la hace estallar. Sal del área antes de que termine el compás.",
        "Lanza tres disparos en fila. Esquiva la serie completa antes de acercarte.",
        "Abre un abanico de proyectiles desde el aire. A distancia hay más espacio entre ellos.",
        "El fuego avanza por el suelo en una barrida. Salta el frente de llamas.",
        "Lanza dos puntas en sentidos opuestos. Cambia de altura para evitar ambas.",
        "Atraviesa plataformas para perseguirte. Alterna la guadaña con una onda expansiva y una descarga de veneno.",
        "A media vida invoca dos guardianes. Derrótalos para romper el vínculo y esquiva su picado.",
        "Invoca guardianes para proteger su sello. Rompe el escudo y persíguelo entre plataformas durante el vuelo.",
        "Messifer la invoca para defender el sello. Desciende en línea recta hacia el jugador más cercano.",
        "Guarda el sello de Messifer. Da un salto en arco hacia su presa y deja una abertura al aterrizar.",
        "Corre hacia ti durante la persecución final. Salta sobre los colmillos o usa el corte antes del contacto.",
        "Vigila la huida desde el aire. Lanza una bola de fuego que desciende y continúa a ras del suelo."
    };
    static readonly string[] guests={"Médico de la Peste","Madremonte","Messifer","Ala umbría","Lobo de hielo","Jabalí volcánico","Farol errante"};
    static readonly string[][] techniques={
        new[]{"Onda de peste","Triple descarga","Guadañazo"},
        new[]{"Hojas cortantes","Embestida","Lanza de espino","Picado diagonal","Pacto de raíces"},
        new[]{"Estruendo","Azufre","Guadaña","Campanas","Fuego en vuelo","Invocación"},
        new[]{"Picado","Carga en la persecución"},new[]{"Salto glacial"},new[]{"Carga frontal"},new[]{"Bola de fuego"}
    };
    bool fieldGuide;
    int guideLevel=1,guideRow,technique;
    float guideStart;
    readonly List<int> guideIds=new();
    readonly Dictionary<int,string> guideNames=new();
    readonly Threat specimen=new();
    readonly Foe example=new();
    int GuideId=>guideIds[guideRow];
    void OpenGuide(){
        if(!square) square=Sprite.Create(Texture2D.whiteTexture,new Rect(0,0,Texture2D.whiteTexture.width,Texture2D.whiteTexture.height),Vector2.one*.5f,Texture2D.whiteTexture.width);
        fieldGuide=true;
        GuideLevel(0);
    }
    void CloseGuide(){
        fieldGuide=false;
        specimen.sheet=null;
        ClearCreatures();
    }
    void GuideLevel(int step){
        guideLevel=(guideLevel+step+10)%11+1;
        guideIds.Clear();
        if(guideLevel==11) {
            for(int id=48;id<48+guests.Length;id++) guideIds.Add(id);
        } else {
            foreach(int id in AtlasPlan.Load(guideLevel).creatures) {
                if(guideIds.Contains(id))continue;
                guideIds.Add(id);
                if(!guideNames.ContainsKey(id))
                    guideNames[id]=JsonUtility.FromJson<CreatureSheet>(Resources.Load<TextAsset>("Bestiary/F"+id+"Info").text).name;
            }
            guideIds.Sort();
        }
        SelectGuide(0);
    }
    void SelectGuide(int row){
        guideRow=(row+guideIds.Count)%guideIds.Count;
        technique=0;
        guideStart=Time.unscaledTime;
        ClearCreatures();
        int id=GuideId;
        specimen.sheet=id<48?LoadCreature(id):null;
        if(id==48 || id==50)LoadRigArt(id==50);
        if(id==49)LoadMotherArt();
        if(id==50){
            LoadFlightArt();
            LoadFissure();
            if(!sickle)sickle=ForgeScythe();
        }
        if(id>=50 && !enemies[0,0])LoadMonsters();
    }
    void GuideKeys(){
        var kb=Keyboard.current;
        if(kb==null)return;
        if(kb.leftArrowKey.wasPressedThisFrame) GuideLevel(-1);
        if(kb.rightArrowKey.wasPressedThisFrame) GuideLevel(1);
        if(kb.upArrowKey.wasPressedThisFrame) SelectGuide(guideRow-1);
        if(kb.downArrowKey.wasPressedThisFrame) SelectGuide(guideRow+1);
        if(kb.spaceKey.wasPressedThisFrame) ChangeTechnique(1);
    }
    void ChangeTechnique(int step){
        int count=GuideId<48?1:techniques[GuideId-48].Length;
        technique=(technique+step+count)%count;
        guideStart=Time.unscaledTime;
    }
    string GuideName(int id)=>id<48?guideNames[id]:guests[id-48];
    string GuideLife(int id){
        if(id==54)return "Inalcanzable";
        if(id==53 || id==51 && technique==1)return "1 golpe";
        if(id==48)return DoctorLife.ToString();
        if(id==49)return MotherLife(true)+" / "+MotherLife(false);
        if(id==50)return MesiferLife(1)+" / "+MesiferLife(2);
        if(id>50)return SummonLife(1)+" / "+SummonLife(2);
        var roster=AtlasPlan.Load(guideLevel).creatures;
        int low=int.MaxValue,high=0;
        for(int i=0;i<roster.Length;i++)if(roster[i]==id){
            int hp=CreatureHealth(guideLevel,EnemyType(guideLevel,i),id);
            low=Mathf.Min(low,hp);high=Mathf.Max(high,hp);
        }
        return low==high?low.ToString():low+" a "+high;
    }
    static int GuideDamage(int level,int id,int move)=>id switch {
        7 or 19 or 21 or 23 or 35 or 38=>0,
        49=>move==3?2:move==4?0:1,
        50=>move==2?2:move==5?0:1,
        >=48=>1,_=>EnemyDamage(level)
    };
    void DrawFieldGuide(){
        Box(new Rect(0,0,uiWidth,uiHeight),InkBlue,.87f);
        float x=uiWidth*.5f-453,y=uiHeight*.5f-265;
        TextAt(new Rect(x,y,300,51),"Bestiario",38,Cream,false,true);
        TextAt(new Rect(x+278,y+10,421,30),usingPad?"LB / RB   Cambiar sección     ·     A   Elegir":"Izquierda / derecha   Sección     ·     Arriba / abajo   Enemigo",12,Lilac,true);
        if(Button(new Rect(x+785,y+7,121,34),"Volver")){CloseGuide();return;}
        y+=58;
        if(Button(new Rect(x,y,39,36),"<"))GuideLevel(-1);
        if(Button(new Rect(x+218,y,39,36),">"))GuideLevel(1);
        TextAt(new Rect(x+39,y,179,36),guideLevel==11?"Jefes y desenlace":$"Nivel  {guideLevel:00}   /   10",16,Gold,true,true);
        TextAt(new Rect(x,y+39,257,36),guideLevel==11?"Arenas y persecución":titles[guideLevel-1],14,Lilac,true);
        for(int i=0;i<guideIds.Count;i++){
            var r=new Rect(x,y+80+i*43,257,37);
            if(Button(r,GuideName(guideIds[i]),guideRow==i))SelectGuide(i);
        }
        if(guideLevel!=11){
            if(Button(new Rect(x,y+433,257,35),"Jefes y desenlace"))GuideLevel(11-guideLevel);
        }else if(Button(new Rect(x,y+433,257,35),"Volver al primer nivel"))GuideLevel(1);
        x+=279;
        Box(new Rect(x,y,627,468),"77608E",.7f,18);
        Box(new Rect(x+1,y+1,625,466),"17142F",1,17);
        int id=GuideId;
        var sheet=specimen.sheet;
        bool chase=id>=53 || id==51 && technique==1;
        string tag=id<48?(Rooted(id)?"FIJO":sheet.air?"AÉREO":"TERRESTRE"):chase?"PERSECUCIÓN":id>=51?"INVOCACIÓN":"JEFE";
        TextAt(new Rect(x+24,y+9,450,42),GuideName(id),29,Cream,false,true);
        Box(new Rect(x+485,y+17,119,25),"433259",1,13);
        TextAt(new Rect(x+485,y+17,119,25),tag,11,Gold,true);
        TextAt(new Rect(x+25,y+49,580,41),id==51 && chase?"En la persecución final vuela bajo y carga al verte. Salta o intercepta la carga con un corte.":notes[id],14,Lilac);
        // Keep the panel offset in the same matrix as every joint and projectile.
        // A GUI group applies its own offset before rotations, moving their pivots.
        var screen=GUI.matrix;
        GUI.matrix=screen*Matrix4x4.Translate(new Vector3(x+12,y+98,0));
        Box(new Rect(0,0,603,224),"0D0C23",1,12);
        DrawSpecimen(id);
        GUI.matrix=screen;
        int count=id<48?1:techniques[id-48].Length;
        if(count>1){
            if(Button(new Rect(x+23,y+332,40,33),"<"))ChangeTechnique(-1);
            if(Button(new Rect(x+564,y+332,40,33),">"))ChangeTechnique(1);
        }
        string attack=id<48?sheet.attack:techniques[id-48][technique];
        TextAt(new Rect(x+65,y+329,497,38),count==1?attack:$"{technique+1} / {count}     {attack}",20,Gold,true,true);
        int damage=GuideDamage(guideLevel,id,technique);
        void Stat(int col,string key,string value){
            float left=x+15+col*151;
            TextAt(new Rect(left,y+377,144,23),key,11,Lilac,true);
            TextAt(new Rect(left,y+402,144,38),value,19,Cream,true,true);
            if(col!=0)Box(new Rect(left-4,y+382,1,53),"664D82",.65f);
        }
        Stat(0,id is 49 or 50?"VIDA SOLO / DÚO":id>=51 && !chase?"VIDA OLEADA 1 / 2":"VIDA",GuideLife(id));
        Stat(1,"DAÑO DEL ATAQUE",chase?"Letal":damage==1?"1 corazón":damage+" corazones");
        Stat(2,"PREPARACIÓN",id==36?"Al morir":id==31?"Continua":guideWind.ToString("0.00")+" s");
        Stat(3,"EJECUCIÓN",id==31 || chase && id!=54?"Continua":id==50 && technique==5?"Por oleadas":guideStrike.ToString("0.00")+" s");
    }

    float guideWind,guideStrike;
    Vector2 guideOrigin;
    float guideScale;
    Vector2 GuidePoint(Vector2 p)=>guideOrigin+new Vector2(p.x,-p.y)*guideScale;

    void GuideEffect(Sprite image,Vector2 pos,float w,float h,string tint,float alpha=1,float angle=0)
    {
        // Fit the complete area of effect without shrinking the caster.
        int id=specimen.sheet.id;
        if(image==shock && id is 7 or 21 or 23 or 28 or 35){
            float radius=id switch {7=>6.6f,21=>DrumRange,23=>6.4f,28=>5.6f,_=>5.8f};
            w=h=w*180/(2.32f*radius*guideScale);
        }
        if(id==37)pos=example.pos+(pos-example.pos)*.49f;
        Vector2 at=GuidePoint(pos);
        Color old=GUI.color,c=Ink(tint);
        c.a=alpha;GUI.color=c;
        if(angle==0)GuideCrop(image,at,w*guideScale,h*guideScale);
        else Stamp(image,at.x,at.y,w*guideScale,h*guideScale,-angle);
        GUI.color=old;
    }
    static void GuideCrop(Sprite image,Vector2 at,float width,float height){
        if(width<=0 || height<=0)return;
        float left=at.x-width*.5f,top=at.y-height*.5f;
        Rect dst=Rect.MinMaxRect(Mathf.Max(0,left),Mathf.Max(0,top),Mathf.Min(603,left+width),Mathf.Min(191,top+height));
        if(dst.width<=0 || dst.height<=0)return;
        var r=image.rect;var t=image.texture;
        var uv=new Rect((r.x+(dst.x-left)*r.width/width)/t.width,
            (r.yMax-(dst.yMax-top)*r.height/height)/t.height,
            dst.width*r.width/width/t.width,dst.height*r.height/height/t.height);
        GUI.DrawTextureWithTexCoords(dst,t,uv);
    }
    void GuideTiming(int id,out float rest){
        rest=.94f;
        if(id<48){
            var sheet=specimen.sheet;
            float Seconds(int phase){
                example.cycle=phase;
                return sheet.Duration(phase)/CreatureStep(guideLevel,example,1,sheet.wind,false);
            }
            guideWind=Seconds(Warning);
            guideStrike=Seconds(Strike);
            rest=Seconds(Recover);
        }else if(id==48){
            guideWind=(technique==2?.4f:.65f)/1.14f;
            guideStrike=DoctorDuration(technique+1)/1.14f;
        }else if(id==49){
            guideWind=technique==4?0:1.14f/1.16f;guideStrike=technique==4?1.25f/1.16f:MotherDuration(technique)/1.16f;rest=1.6f/1.16f;
        }else if(id==50){
            float rate=technique==3?1.51f:1.17f;
            guideWind=(technique==3?1.03f:technique>=4?0:1.42f)/rate;
            guideStrike=(technique<4?RitualLength(technique):Crossing)/rate;
        }else if(id==54){
            guideWind=LastPursuit.AimTime;guideStrike=1.98f-guideWind;
        }else if(id==53 || id==51 && technique==1){
            guideWind=.36f;guideStrike=1.4f;
        }else{
            guideWind=.82f;
            guideStrike=durations[id==51?(int)Species.Bat:(int)Species.Wolf]/EnemySpeed(10);
        }
    }
    // Some atlases include empty vanishing frames. Only exploding creatures disappear.
    public static int GuideFrame(int id,int frame){
        if(id is 0 or 8 or 16 && frame>=33 && frame<=37)return frame<36?32:38;
        if(id==18 && frame>=5 && frame<=36)return frame<30?4:37;
        return frame;
    }
    void DrawSpecimen(int id){
        GuideTiming(id,out float rest);
        if(Event.current.type!=EventType.Repaint)return;
        float age=Time.unscaledTime-guideStart,total=guideWind+guideStrike+rest;
        float clock=Mathf.Repeat(age,total);
        int phase=clock<guideWind?Warning:clock<guideWind+guideStrike?Strike:Recover;
        float u=phase==Warning?clock/guideWind:phase==Strike?(clock-guideWind)/guideStrike:(clock-guideWind-guideStrike)/rest;
        float charge=phase==Warning?Mathf.SmoothStep(0,1,u):phase==Strike?1-Mathf.SmoothStep(0,1,u*4):0;
        float hit=phase==Strike?Mathf.Sin(Mathf.PI*u):0;
        float travel=phase==Warning?0:phase==Strike?u:1-Mathf.SmoothStep(0,1,u);
        bool radial=id is 7 or 13 or 21 or 23 or 28 or 31 or 35 or 36 or 37 or 38 or 41 or 47;
        float center=radial || id==49 && technique==4 || id==48 && technique==0 || id==50 && technique!=2 && technique!=4?301:176;
        var old=GUI.color;
        GUI.color=new Color(.71f,.52f,1,.34f);
        GuideCrop(halo,new Vector2(center,110),380,285);
        GUI.color=new Color(1,1,1,.29f);
        GUI.DrawTexture(new Rect(center-107,3,214,214),orbit);
        GUI.color=old;
        Box(new Rect(23,182,557,1),"85679E",.6f);
        for(int i=0;i<9;i++)Jewel(61+60*i,182,4,Gold);
        if(id<48){
            var a=specimen.sheet;
            var f=example;
            f.attack=1;f.cycle=phase;f.timer=a.Duration(phase)*(1-u);
            guideScale=id is 37 or 28 or 7 or 23 or 35 or 45?30:id is 2 or 9 or 21 or 24 or 41?36:43;
            guideOrigin=new Vector2(center,182);
            f.start=new Vector2(0,a.Lift);
            f.target=new Vector2(4.7f,.55f);
            f.pos=f.start;
            f.emberA=new Vector2(4.7f,1.5f);
            float advance=phase!=Strike?travel:id switch {
                22=>Mathf.SmoothStep(0,1,u/.51f),29=>Mathf.SmoothStep(0,1,u/.4f),
                32=>Mathf.SmoothStep(0,1,u*3),0 or 4 or 5=>Mathf.SmoothStep(0,1,u),_=>u
            };
            if(id is 0 or 8 or 16 or 22 or 29 or 32 or 42 or 4 or 5)
                f.pos=Vector2.Lerp(f.start,new Vector2(4.7f,id is 4 or 5 or 29?.62f:a.Lift),advance);
            if(phase==Strike){
                if(id==5)f.pos.y=Mathf.Lerp(a.Lift,.62f,Mathf.SmoothStep(0,1,u*5));
                if(id==32)f.pos.y+=.73f*Mathf.Sin(Mathf.PI*Mathf.Min(1,u*3));
                if(id==42)f.pos=InkLeap(f,u);
            }
            if(id==10)f.pos.x=5*hit;
            if(id==24)f.pos.x=4.7f*(phase==Warning?charge:phase==Strike?1:travel);
            if(id==31)f.pos.y=2.8f;
            if(id==21)f.pos.y=2.6f;
            if(id is 7 or 23 or 28 or 35 or 37)f.pos.y=86/guideScale;
            if(id==45)f.start.y=f.pos.y=4.3f;
            if(id==1)for(int k=0;k<9;k++)
                GuideEffect(shock,f.pos+new Vector2(-.21f,.58f+.093f*k),k%2==0?.1f:.06f,.16f,"D5A464");
            Vector2 at=GuidePoint(f.pos);
            float size=2.05f*a.Height*guideScale;
            float zoom=id==45?1.48f:a.air || id is 21 or 31?1.1f:1.34f;
            if(id==18){
                zoom+=.05f*charge+.055f*Mathf.Sin(u*6*Mathf.PI)*hit;
                var tint=GUI.color;
                GUI.color=new Color(.38f,.87f,1,.74f*(charge+hit));
                Stamp(halo,at.x,at.y,166,142);
                GUI.color=tint;
            }
            Stamp(a.frames[GuideFrame(id,a.Frame(f))],at.x,at.y-size*(.0625f+.25f*(zoom-1)),size*zoom,size*zoom,0,id!=7);
            if(phase==Strike || id==31)Pattern(specimen,f,u,true,true);
            if(phase==Strike && id is 15 or 20 or 27 && (id!=27 || u>=4f/18)){
                float v=id==27?Progress(u,4f/18):u;
                float y=id==15?.24f+1.5f*Mathf.Abs(Mathf.Sin(Mathf.PI*(.27f+1.73f*v))):id==27?.39f:.8f;
                GuideEffect(id==27?a.payload:id==20?streak:ember,new Vector2((id==27?1.05f:.75f)+v*8,y),
                    id==27?1.14f:id==20?1.38f:.57f,id==27?1.14f:id==20?.29f:.57f,
                    id==15?"D7FF84":"FFFFFF",1,id==27?-v*680:0);
            }
        }else GuideBoss(id,center,phase,u,charge,hit,travel);
        string caption=id==31?"Péndulo":phase==Warning?"Preparación":phase==Strike?"Ataque":id is 13 or 36?"Reaparición":"Recuperación";
        TextAt(new Rect(16,191,180,24),caption,12,phase==Strike?Gold:Lilac);
        Box(new Rect(149,202,436,3),"3A3051",1,2);
        Box(new Rect(149,202,436*clock/total,3),Gold,1,2);
    }
    void GuideBoss(int id,float x,int phase,float u,float charge,float hit,float travel){
        bool active=phase==Strike;
        int frame=(int)(Time.unscaledTime*18)&3;
        int pose=phase==Warning?1:active?2:3;
        float drift=2*Mathf.Sin(Time.unscaledTime*3);
        if(id==54){
            Stamp(enemies[2,pose],x,69+drift,115,115,0,true);
            if(active){
                var point=LastPursuit.Orb(0,LastPursuit.AimTime+guideStrike*u);
                Stamp(fireball[frame],x+370*u,181-.61f*point.y,74,32,u<.21f?45:0);
            }
            return;
        }
        if(id==53 || id==51 && technique==1){
            Stamp(enemies[id==53?1:0,pose],x+244*travel,126+drift-6*hit,142,142,charge*10,true);
            return;
        }
        if(id>=51){
            Stamp(enemies[id==51?0:3,pose],x+244*travel,107+(id==51?50*(travel-.5f):-36*hit),146,146,hit*14,true);
            return;
        }
        if(id==49){
            var sp=mother[pose];
            bool dive=technique==3;
            float slide=dive && active?u*(.45f+.55f*u):travel;
            float cx=x+(technique==1 || dive?230*slide:0);
            float cy=105+drift-(dive?48*(phase==Warning?charge:active?1-slide:0):0);
            float size=dive?108:150;
            Stamp(sp,cx,cy,size*sp.rect.width/sp.rect.height,size,charge*4+hit*(dive?26:7),true);
            if((dive || technique==2) && phase!=Recover) {
                float tilt=(dive?34:0)-(phase==Warning?(1-u)*54:0);
                Stamp(lance,cx+27+(active && !dive?80*Reach(u):0),cy+14,155,26,tilt);
            }
            if(technique==4 && active) {
                Stamp(shock,cx,cy,170,170);
                for(int j=0;j<2;j++)
                    Stamp(LoadCreature(j==0?12:14).frames[Mathf.Min(11,(int)(12*u))],
                        cx+(j==0?-172:172),146,94,94,0,j==0);
            }
            if(active && technique==0){
                example.start=Vector2.zero;example.target=Vector2.right*10;
                for(int i=0;i<3;i++){
                    var leaf=LeafPath(example,u,i);
                    Stamp(razorLeaf,x+34.5f*leaf.x,180-37*leaf.y,48,48,24*Mathf.Cos(u*9+i));
                }
            }
            return;
        }
        bool demon=id==50;
        if(demon && technique==2)x+=214*travel;
        if(demon && technique==4)x+=236*travel;
        float foot=183+drift-(demon && technique==4?18*hit:0);
        GuideRig(demon,x,foot,charge,hit);
        if(!active)return;
        if(!demon){
            if(technique==0)Stamp(acidWave[frame],x,96,185*u,185*u,105*u);
            if(technique==1)for(int j=-1;j<=1;j++)Stamp(venom[frame],x+40+320*u,96+66*j*u,84,34,j*13);
            if(technique==2)Stamp(hostileArt[5,frame],x+67,108,132,132,Mathf.Lerp(-50,50,u),true);
        }else switch(technique){
            case Toll:case Convergence:
                for(int side=-1;side<=1;side+=2)Stamp(fireball[frame],x+side*245*(technique==Toll?u:1-u),160,90,39,0,technique==Toll?side<0:side>0);
                break;
            case Sulfur:
                float h=144*Mathf.Clamp01(Mathf.Min(u*12,(1-u)*6));
                for(int j=-1;j<=1;j++)Stamp(fissure,x+j*152,182-h*.5f,56,h);
                break;
            case Swoop:
                Stamp(hostileArt[0,frame],x,110,137,137,720*u,true);
                Stamp(sickle,x,110,155,155,720*u);
                break;
            case 4:
                example.start=Vector2.zero;
                example.emberA=new Vector2(3,0);example.emberB=new Vector2(7,0);
                for(int j=0;j<2;j++){
                    var point=ChaseBolt(example,j,u);
                    Stamp(fireball[frame],176+40*point.x,149-38*point.y,69,29,j==0?34:16);
                }
                break;
            case 5:
                Stamp(shock,x,114,300*hit,146*hit);
                float size=103*Mathf.SmoothStep(0,1,u*2);
                for(int j=0;j<2;j++)Stamp(enemies[j*3,0],x+(j==0?-1:1)*(54+113*u),124,size,size,0,j==0);
                break;
        }
    }
    void GuideRig(bool demon,float x,float foot,float charge,float hit){
        var original=GUI.matrix;
        int rig=demon?1:0;
        float height=demon?146:142;
        void Part(int index,float scale){
            Sprite sp=index>=4?flightArt[index-4]:rigArt[rig,index];
            var r=sp.rect;
            Stamp(sp,(r.width*.5f-sp.pivot.x)*scale,(sp.pivot.y-r.height*.5f)*scale,r.width*scale,r.height*scale);
        }
        GUI.matrix=original*Matrix4x4.TRS(new Vector3(x,foot),Quaternion.Euler(0,0,hit*9-charge*4),new Vector3(-1,1,1));
        var root=GUI.matrix;
        float unit=height/1254;
        if(demon){
            for(int i=0;i<4;i++){
                float side=i%2==0?-1:1,scale=i<2?1:.65f;
                float beat=Mathf.Sin(Time.unscaledTime*4-i/2*.72f);
                GUI.matrix=root*Matrix4x4.TRS(new Vector3(.038f*height*side,-height*(i<2?.6f:.51f)),
                    Quaternion.Euler(0,0,side*((i<2?8:33)-12*beat)),new Vector3(side*scale,scale,1));
                Part(5,height/1220);
            }
            GUI.matrix=root*Matrix4x4.Translate(new Vector3(.029f*height,-.795f*height));
            Part(7,height/1180);
        }
        for(int j=0;j<2;j++){
            if(j==1) {
                GUI.matrix=root;
                if(demon){
                    Part(6,height/920);
                    GUI.matrix=root*Matrix4x4.Translate(new Vector3(-.009f*height,-.692f*height));
                    Part(4,height/1600);
                }else Part(0,unit);
            }
            float side=j==0?-1:1;
            float angle=side*(18+charge*70)+hit*69;
            GUI.matrix=root*Matrix4x4.TRS(new Vector3(side*.055f*height,-height*(demon?.625f:.656f)),Quaternion.Euler(0,0,-angle),Vector3.one*.72f);
            Part(1,unit);
            GUI.matrix*=Matrix4x4.TRS(new Vector3(0,.157f*height),Quaternion.Euler(0,0,12-side*(18+charge*32)),Vector3.one);
            Part(2,unit);
            if(j==0 && !demon){
                GUI.matrix*=Matrix4x4.TRS(new Vector3(-.032f*height,.2f*height),Quaternion.Euler(0,0,33-91*charge-128*hit),Vector3.one);
                Part(3,1.85f*unit);
            }
            else Stamp(demon?fireball[(int)(Time.unscaledTime*18)&3]:ember,0,.22f*height,24+charge*26,18+charge*19,-80);
        }
        GUI.matrix=original;
    }
}
