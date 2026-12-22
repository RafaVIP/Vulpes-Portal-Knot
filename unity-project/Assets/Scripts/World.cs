using UnityEngine;
using UnityEngine.SceneManagement;

public partial class KnotGame
{
    static readonly string[] titles={"Umbral del Alba","Terrazas de Relevo","Cantera del Pisotón","Ruinas del Umbral Móvil","Valles de Escarcha","Observatorio Espejo","Pozo del Pogo y el Riel","Fractura en Movimiento","Santuario del Hilo","El Nudo del Abismo"};
    static readonly string[] heroes={"Vulpes","Panda","Pingüino"};
    readonly Rigidbody2D[] bodies=new Rigidbody2D[2];
    readonly SpriteRenderer[] skins=new SpriteRenderer[2], nodes=new SpriteRenderer[4];
    readonly Vector2[] targets=new Vector2[4];
    readonly float[] grace=new float[2], jump=new float[2], dash=new float[2], facing={1,-1};
    GameObject world;
    Sprite square;
    SpriteRenderer thread, gate, mist;
    float exit, lastSnap, hurt;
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
    void Rock(float x,float top,float width)
    {
        anchors.Add(new Vector2(x,top+1));
        float h=width/island.bounds.size.x;
        var tile=Shape("Isla",new Vector2(x,top-h*.335f),h,h,"FFFFFF",0);
        tile.sprite=island;
        var floor=new GameObject("Superficie");
        floor.transform.SetParent(world.transform);
        floor.transform.position=new Vector2(x,top-.1f);
        floor.layer=Ground;
        var collider=floor.AddComponent<BoxCollider2D>();
        collider.size=new Vector2(width*.96f,.2f);
        collider.usedByEffector=true;
        floor.AddComponent<PlatformEffector2D>().useOneWay=true;
    }
    void Build(GameState next)
    {
        s=next;
        Time.timeScale=1;
        boss=orb=rail=shield=mist=null;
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
        PlaceMap();
        Landscape();
        echo=Shape("Umbral",default,2,2,"FFA969",3); echo.sprite=arch;
        thread=Shape("Hilo",default,1,.1f,"BC79FF",4);
        for(int i=0;i<2;i++) {
            left[i]=i==1;
            grace[i]=jump[i]=dash[i]=edges[i]=0;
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
            skin.sprite=cast[Rules.Hero(s.roster,i)];
        }
        Physics2D.IgnoreCollision(bodies[0].GetComponent<Collider2D>(),bodies[1].GetComponent<Collider2D>());
        SetPieces();
        lastSnap=-10; hurt=0;
    }
    bool Full => s.nodes==Rules.Mask(s.levelId);
    bool Together(float x) => s.position[0].y>=0 && s.position[1].y>=0 && Mathf.Abs(s.position[0].x-x)<1.5f && Mathf.Abs(s.position[1].x-x)<1.5f;
    string Hint()
    {
        if(s.campaignComplete) return "¡Vínculo restaurado!   ·   Campaña completa";
        if(s.bonus>0) return $"Sprint   {s.bonus:0.0} s   ·   Alcanzad el portal";
        if(s.phase>0) return "Messifer   ·   "+new[]{"","Guardia: Vulpes 1 y Panda 2","Falla: Vulpes 1","Altar: ambos confirman con Intro / G","Hielo: Pingüino 2 y Panda 2","Altar: recuperad a Vulpes con Intro / G","Colapso: separaos 8 m y usa Espejo 3"}[s.phase];
        if(NeedsChord && !Full) return "Estira el hilo 6 m para encender los nodos dorados";
        return heroes[Rules.Hero(s.roster,0)]+" + "+heroes[Rules.Hero(s.roster,1)]+"   ·   "+(Full?"Salida a la derecha":s.levelId==1?"Reúne los nodos de ambos lados":"Intro / G en altar violeta"+(s.levelId==4||s.levelId==7?"   ·   Ambos abajo en rosa para sprint":""));
    }
    void LateUpdate()
    {
        Ambience();
        if(!playing) return;
        DrawEncounter(); RenderEffects(); AnimateScenery();
        bool pause=lost||saving||s.campaignComplete;
        for(int i=0;i<2;i++) {
            bodies[i].simulated=!pause;
            skins[i].sprite=cast[Rules.Hero(s.roster,i)];

        }
        var a=bodies[0].position; var b=bodies[1].position;
        var mid=(a+b)/2; var d=b-a;
        thread.transform.position=mid;
        thread.transform.rotation=Quaternion.Euler(0,0,Mathf.Atan2(d.y,d.x)*Mathf.Rad2Deg);
        int tension=Rules.Tension(d.magnitude,tuning);
        thread.transform.localScale=new Vector3(d.magnitude,.12f/(1+tension),1);
        thread.color=Ink(tension>=2 && Mathf.Sin(Time.time*20)>0?"FF3857":"C771FF");
        PulseNodes();
        gate.color=Ink(Full||s.bonus>0?"5FE7AD":"893B68");
        transform.position=Vector3.Lerp(transform.position,new Vector3(mid.x,mid.y+1,-10),1-Mathf.Exp(-9*Time.deltaTime));
        view.orthographicSize=Mathf.Max(4.45f,(d.magnitude*.5f+4)/view.aspect,Mathf.Abs(d.y)*.5f+3);
    }
}
