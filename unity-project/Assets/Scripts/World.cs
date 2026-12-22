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
    SpriteRenderer thread, gate;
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
    void Rock(float x,float top,float width,float height)
    {
        var tile=Shape("Roca",new Vector2(x,top-height/2),width,height,"39316B");
        tile.gameObject.layer=Ground;
        tile.gameObject.AddComponent<BoxCollider2D>();
        Shape("Musgo",new Vector2(x,top),width,.09f,"61D8C6",1);
    }
    void Build(GameState next)
    {
        s=next;
        Time.timeScale=1;
        boss=orb=rail=shield=null;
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
        for(int i=0;i<110;i++) {
            float size=.03f+.012f*(i%4);
            Shape("Luz",new Vector2((i*17.17f)%54-24,Mathf.Sin(i*77)*6+4),size,size,"8F83C8",-3);
        }
        int n=Count(Rules.Mask(s.levelId));
        exit=bonus?16:6+5*(n/2);
        Rock(0,0,6,4);
        if(bonus) {
            for(int j=1;j<=4;j++) Rock(4*j,j%2,2.6f,1);
        } else {
            for(int j=0;j<n;j++) {
                int side=j%2==0?-1:1;
                float x=side*(5+5*(j/2));
                float y=(s.levelId+j)%2==0?1.35f:.4f;
                Rock(x,y,4,4);
                targets[j]=new Vector2(x,y+1);
                nodes[j]=Shape("Nodo",targets[j],.52f,.52f,"FFCF61",3);
                nodes[j].transform.rotation=Quaternion.Euler(0,0,45);
            }
            Rock(exit,0,5,4);
            Shape("Altar",new Vector2(0,1),.28f,2,"A375F3");
            if(s.arches && s.levelId>=3) Shape("Arco",new Vector2(5,2),.3f,3,"85DACC");
            if(s.levelId==4 || s.levelId==7) Shape("Bonus",new Vector2(-5,2),.3f,3,"FF74BA");
            if(s.levelId>=4) Shape("Bruma",new Vector2(exit-1.8f,1),1,2,"BF416F");
        }
        gate=Shape("Salida",new Vector2(exit,1.4f),1,2.8f,"724183");
        thread=Shape("Hilo",default,1,.1f,"BC79FF",4);
        for(int i=0;i<2;i++) {
            grace[i]=jump[i]=dash[i]=edges[i]=0;
            var skin=skins[i]=Shape("P"+(i+1),s.position[i],.68f,1,"FFFFFF",5);
            var rb=bodies[i]=skin.gameObject.AddComponent<Rigidbody2D>();
            rb.freezeRotation=true;
            rb.bodyType=online && !host ? RigidbodyType2D.Kinematic : RigidbodyType2D.Dynamic;
            rb.linearVelocity=s.velocity[i];
            skin.gameObject.AddComponent<CapsuleCollider2D>();
            for(int k=-1;k<=1;k+=2) {
                var ear=Shape("Oreja",s.position[i]+new Vector2(k*.23f,.52f),.19f,.27f,"35304B",6);
                ear.transform.SetParent(skin.transform,true);
                var eye=Shape("Ojo",s.position[i]+new Vector2(k*.14f,.18f),.075f,.11f,"201A32",6);
                eye.transform.SetParent(skin.transform,true);
            }
        }
        Physics2D.IgnoreCollision(skins[0].GetComponent<Collider2D>(),skins[1].GetComponent<Collider2D>());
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
        return heroes[Rules.Hero(s.roster,0)]+" + "+heroes[Rules.Hero(s.roster,1)]+"   ·   "+(Full?"Salida a la derecha":s.levelId==1?"Reúne los nodos de ambos lados":"Intro / G en altar violeta"+(s.levelId==4||s.levelId==7?"   ·   Ambos abajo en rosa para sprint":""));
    }
    void LateUpdate()
    {
        if(!playing) return;
        DrawEncounter();
        bool pause=lost||saving||s.campaignComplete;
        for(int i=0;i<2;i++) {
            bodies[i].simulated=!pause;
            skins[i].color=Ink(Rules.Hero(s.roster,i) switch {0=>"FF9255",1=>"FFF3D1",_=>"59CEF0"});
        }
        var a=bodies[0].position; var b=bodies[1].position;
        var mid=(a+b)/2; var d=b-a;
        thread.transform.position=mid;
        thread.transform.rotation=Quaternion.Euler(0,0,Mathf.Atan2(d.y,d.x)*Mathf.Rad2Deg);
        int tension=Rules.Tension(d.magnitude,tuning);
        thread.transform.localScale=new Vector3(d.magnitude,.12f/(1+tension),1);
        thread.color=Ink(tension>=2 && Mathf.Sin(Time.time*20)>0?"FF3857":"C771FF");
        if(s.bonus<=0) for(int j=0;j<Count(Rules.Mask(s.levelId));j++) nodes[j].enabled=(s.nodes&(1<<j))==0;
        gate.color=Ink(Full||s.bonus>0?"5FE7AD":"893B68");
        transform.position=Vector3.Lerp(transform.position,new Vector3(mid.x,mid.y+1,-10),1-Mathf.Exp(-9*Time.deltaTime));
        view.orthographicSize=Mathf.Max(5.6f,(d.magnitude*.5f+4)/view.aspect,Mathf.Abs(d.y)*.5f+3);
    }
}
