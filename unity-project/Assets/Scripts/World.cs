using UnityEngine;
using UnityEngine.SceneManagement;

public partial class KnotGame
{
    static readonly string[] titles={"Umbral del Alba","Terrazas de Relevo","Cantera del Pisotón","Ruinas del Umbral Móvil","Valles de Escarcha","Observatorio Espejo","Pozo del Pogo y el Riel","Fractura en Movimiento","Santuario del Hilo","El Nudo del Abismo"};
    static readonly string[] heroes={"Vulpes","Panda","Pingüino"};
    readonly Rigidbody2D[] bodies=new Rigidbody2D[2];
    readonly SpriteRenderer[] skins=new SpriteRenderer[2], nodes=new SpriteRenderer[4];
    readonly Vector2[] targets=new Vector2[4];
    readonly float[] iceBurst=new float[2], coast=new float[2];
    bool IceDashing(int i) => iceBurst[i]!=0 && Hero(i)==2;
    readonly float[] grace=new float[2], jump=new float[2], dash=new float[2], facing={1,-1};
    GameObject world;
    Sprite square;
    SpriteRenderer thread, gate, mist;
    float exit;
    readonly float[] hurt=new float[2];
    string loaded="";
    const int Ground=8;
    static int Count(int bits) { int n=0; for(;bits>0;bits>>=1) n+=bits&1; return n; }
    static Color Ink(string hex) { ColorUtility.TryParseHtmlString("#"+hex,out var color); return color; }
    SpriteRenderer Shape(string name,Vector2 pos,float w,float h,string color,int order=0)
    {
        var go=new GameObject(name);
        go.transform.SetParent(world.transform);
        go.transform.position=pos;
        go.transform.localScale=new Vector3(w,h,1);
        var sr=go.AddComponent<SpriteRenderer>();
        sr.sprite=square; sr.color=Ink(color); sr.sortingOrder=order;
        return sr;
    }
    void Rock(float x,float top,float width,bool special=false)
    {
        anchors.Add(new Vector2(x,top+1));
        RegisterSurface(x,top,width,special);
    }
    void Build(GameState next)
    {
        if(s==null || s.levelId!=next.levelId) objectiveStart=Time.time;
        s=next; chart=paused=flight=false; destination=null;
        // A held menu confirmation must be released before it can cast.
        down[0]=down[1]=127; move[0]=move[1]=Vector2.zero;
        Time.timeScale=1;
        rail=shield=mist=null;
        if(world) { world.SetActive(false); Destroy(world); }
        if(!square) square=Sprite.Create(Texture2D.whiteTexture,new Rect(0,0,Texture2D.whiteTexture.width,Texture2D.whiteTexture.height),Vector2.one*.5f,Texture2D.whiteTexture.width);
        string level="N"+s.levelId.ToString("00");
        if(loaded!=level || !SceneManager.GetSceneByName(level).isLoaded) {
            if(loaded.Length>0 && SceneManager.GetSceneByName(loaded).isLoaded) SceneManager.UnloadSceneAsync(loaded);
            SceneManager.LoadScene(level,LoadSceneMode.Additive);
            loaded=level;
        }
        bool bonus=s.bonus>0;
        if(bonus && !SceneManager.GetSceneByName("Sprint").isLoaded) SceneManager.LoadScene("Sprint",LoadSceneMode.Additive);
        if(!bonus && SceneManager.GetSceneByName("Sprint").isLoaded) SceneManager.UnloadSceneAsync("Sprint");
        world=new GameObject("Mapa");
        DontDestroyOnLoad(world);
        rifts.Clear(); PlaceMap(); Vortex(gate);
        gateCore=rifts[rifts.Count-1].core;
        Landscape();
        echo=Shape("Umbral",default,2,2,"FFA969",3); echo.sprite=arch; Vortex(echo);
        thread=Shape("Hilo",default,1,.1f,"BC79FF",4);
        for(int i=0;i<party;i++) {
            left[i]=i==1;
            coast[i]=iceBurst[i]=grace[i]=jump[i]=dash[i]=edges[i]=0;
            var root=new GameObject("P"+(i+1));
            root.transform.SetParent(world.transform);
            root.transform.position=s.position[i];
            var skin=skins[i]=Shape("Avatar",s.position[i],1.73f,1.73f,"FFFFFF",5);
            skin.transform.SetParent(root.transform,true);
            var rb=bodies[i]=root.AddComponent<Rigidbody2D>();
            rb.freezeRotation=true;
            rb.bodyType=online && !host ? RigidbodyType2D.Kinematic : RigidbodyType2D.Dynamic;
            rb.linearVelocity=s.velocity[i];
            root.AddComponent<CapsuleCollider2D>().size=new Vector2(.74f,1);
            aura[i]=Shape("Pulso",default,3,3,i==0?"FFC271":"7EECFF",3);
            aura[i].sprite=halo;
            shells[i]=Shape("Cúpula espejo",default,3,3,"FFFFFF",7);
            shells[i].sprite=dome;
            skin.sprite=cast[Hero(i)];
            ResetMotion(i);
        }
        thread.enabled=!solo;
        if(!solo) Physics2D.IgnoreCollision(bodies[0].GetComponent<Collider2D>(),bodies[1].GetComponent<Collider2D>());
        SetPieces(); MakeLinks(); MakeCombatArt(); SpawnMonsters(); PlantShards(); MakeSpirit(); MakeBossThreads();
        hurt[0]=hurt[1]=0;
    }
    bool Full => Rules.ExitOpen(s);
    bool Together(float x) => At(new Vector2(x,.6f));
    string Hint()
    {
        if(!solo && s.portalProtection>0 && Vector2.Distance(s.position[0],s.position[1])>tuning.radius)
            return $"Acercaos a {tuning.radius:0} m antes de que termine la protección";
        if(Grove) return Full?"Cruza el santuario":"La Madremonte · Esquiva sus hojas";
        if(Cathedral) return Full?"Cruza el portal para sellar el cráter":MesiferHint(s.foes[0]);
        if(!flight && s.phase==0 && s.bonus<=0)
            for(int j=0;j<pack.Length;j++)
                if(s.foes[j].cycle==Warning) return monsters[(int)pack[j].kind]+"  ·  "+advice[(int)pack[j].kind];
        if(Slots>=2 && s.phase==0 && s.bonus<=0 && s.time<7 && (Hero(0)==0 || !solo && Hero(1)==0))
            return usingPad?"Stick derecho   Apunta   /   "+XboxButton(online || Hero(0)==0?0:1,PadPortal)+"   Portal":"Ratón   Apunta   /   "+KeyLabel(online || Hero(0)==0?1:PlayerStride+1)+" o "+KeyLabel(PortalAlt)+"   Dispara dos portales";
        if(solo && !practice && !s.campaignComplete && s.bonus<=0) {
            string goal=s.phase switch {
                1=>"Guardia · Vulpes 1 y Panda 2", 2=>"Falla · Vulpes 1",
                4=>"Hielo · Pingüino 2 y Panda 2", 6=>"Devuelve el orbe con Espejo 3",
                _=>Full?"Entra en el santuario":"Reúne los nodos"
            };
            return goal+(usingPad?"   /   "+XboxButton(0,5)+"   Cambiar personaje":"   /   Tab   Cambiar personaje");
        }
        if(FreeExplore && s.bonus<=0) return s.time<5 && !flight?lessons[s.levelId-1]:"V   "+(flight?"Caminar":"Volar")+"     /     Tab   Cambiar personaje     /     Esc   Mapas";
        if(s.campaignComplete) return "¡Vínculo restaurado!   ·   Campaña completa";
        if(s.bonus>0) return $"Sprint   {s.bonus:0.0} s   ·   Alcanzad el portal";
        if(s.phase>0) return "Mesifer   ·   "+new[]{"","Guardia: Vulpes 1 y Panda 2","Falla: Vulpes 1","Altar: ambos confirman con Intro / G","Hielo: Pingüino 2 y Panda 2","Altar: recuperad a Vulpes con Intro / G","A 8 m de distancia, devuelve el orbe con Espejo 3"}[s.phase];
        if(!Full && s.levelId>1 && !Together(0)) return lessons[s.levelId-1];
        return heroes[Rules.Hero(s.roster,0)]+" + "+heroes[Rules.Hero(s.roster,1)]+"   ·   "+(Full?"Busca el santuario verde":s.levelId==1?"Reúne los nodos de ambos lados":"Intro / G en altar violeta"+(s.levelId==4||s.levelId==7?"   ·   Ambos abajo en rosa para sprint":""));
    }
    void LateUpdate()
    {
        Ambience();
        if(!playing) return;
        if(online && !host && !Blizzard) MoveSurfaces();
        Spikes(false); DrawEncounter(); DrawMonsters(); DrawShards(); RenderEffects(); DrawLinks(); AnimateScenery(); DrawCombatArt(); Swirl();
        bool pause=lost||saving||s.campaignComplete||s.transition!=0;
        for(int i=0;i<party;i++) {
            bodies[i].simulated=!pause;
        }
        var a=bodies[0].position; var b=solo?a:bodies[1].position;
        var mid=(a+b)/2; var d=b-a;
        thread.transform.position=mid;
        thread.transform.rotation=Quaternion.Euler(0,0,Mathf.Atan2(d.y,d.x)*Mathf.Rad2Deg);
        int tension=s.portalProtection>0?0:Rules.Tension(d.magnitude,tuning);
        thread.transform.localScale=new Vector3(d.magnitude,.12f/(1+tension),1);
        thread.color=Ink(s.portalProtection>0?"70F8FF":tension>=2 && Mathf.Sin(Time.time*20)>0?"FF3857":"C771FF");
        PulseNodes();
        DrawGate();
        if(s.arena) {
            view.orthographicSize=Mathf.Max(7.15f,11.3f/view.aspect);
            transform.position=new Vector3(0,2.65f,-10);
        } else {
            transform.position=Vector3.Lerp(transform.position,new Vector3(mid.x,mid.y+1,-10),1-Mathf.Exp(-9*Time.deltaTime));
            view.orthographicSize=Mathf.Max(4.45f,(d.magnitude*.5f+4)/view.aspect,Mathf.Abs(d.y)*.5f+3);
        }
        Present(); DrawSpirit(); DrawBossThreads();
    }
}
