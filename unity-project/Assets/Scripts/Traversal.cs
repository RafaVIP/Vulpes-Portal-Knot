using System.Collections.Generic;
using UnityEngine;

public partial class KnotGame
{
    static readonly string[] lessons={
        "Salta entre islas y reúne los dos rombos",
        "Las cintas de bambú empujan en dos direcciones",
        "Los pistones dorados te lanzan hacia arriba",
        "Cruza los péndulos y tensa el hilo 6 m",
        "Deslízate cuesta abajo y frena antes del borde",
        "Cruza los espejos cuando brillen · Tensa el hilo 6 m",
        "Mantén el salto sobre los trampolines para rebotar",
        "Viaja en los rieles y salta cuando se acerquen",
        "Sube con las corrientes y tensa el hilo 6 m",
        "El vórtice reduce la gravedad cerca de las torres"
    };
    static readonly string[] palettes={"B289FF","8DE39F","FFA647","54E3C7","9CEBFF","B59BFF","CDF276","FF85D8","FFD184","F77168"};
    sealed class Surface
    {
        public Vector2 origin,delta;
        public Transform root;
        public BoxCollider2D solid;
        public SpriteRenderer tile,mark;
        public bool special;
        public float width;
    }
    readonly List<Surface> surfaces=new();
    readonly Sprite[] ledges=new Sprite[10];
    void CreateLedges()
    {
        for(int n=1;n<10;n++) {
            Color trim=Ink(palettes[n]), dark=Ink("231937");
            ledges[n]=Paint(128,40,(x,y)=>{
                int edge=Mathf.Min(x,127-x);
                int baseY=n switch {
                    1=>16+(x%18<4?8:0), 2=>22+(x%32<8?12:0), 3=>32-Mathf.Abs(x-64)/3,
                    4=>14+(x*7%23), 5=>22-Mathf.Abs(x%32-16), 6=>12+(int)(13*Mathf.Abs(Mathf.Sin(x*.078f))),
                    7=>x%32<26?21:7, 8=>34-Mathf.Abs(x-64)/3, _=>23+x*13%15
                };
                if(y>baseY || y>edge*2+4) return Color.clear;
                if(y<2) return Color.Lerp(trim,Color.white,.55f);
                if(y<5 || y==baseY-1) return trim;
                bool rune=(x+y)%24==0 || (x-y+24)%24==0;
                float light=rune?.72f:.14f+.2f*Mathf.PerlinNoise(.28f*x,.17f*y);
                return Color.Lerp(dark,trim,light);
            });
        }
    }
    void RegisterSurface(float x,float top,float width,bool special)
    {
        int biome=s.levelId-1;
        var root=new GameObject("Superficie").transform;
        root.SetParent(world.transform);
        root.position=new Vector2(x,top);
        root.gameObject.layer=Ground;
        var floor=root.gameObject.AddComponent<BoxCollider2D>();
        floor.size=new Vector2(width*.97f,.18f);
        floor.offset=Vector2.down*.09f;
        floor.usedByEffector=true;
        root.gameObject.AddComponent<PlatformEffector2D>().useOneWay=true;
        Sprite art=biome==0?island:ledges[biome];
        float h=width/art.bounds.size.x;
        var tile=Shape("Plataforma",new Vector2(x,top-h*(biome==0?.335f:.47f)),h,h,"FFFFFF",0);
        tile.sprite=art;
        tile.transform.SetParent(root,true);
        var mark=Shape("Glifo",new Vector2(x,top+.12f),.15f,.15f,palettes[biome],2);
        mark.transform.SetParent(root,true);
        mark.enabled=special && biome!=0;
        mark.transform.rotation=Quaternion.Euler(0,0,45);
        surfaces.Add(new Surface{root=root,origin=root.position,solid=floor,tile=tile,mark=mark,width=width,special=special});
    }
    void MoveSurfaces()
    {
        for(int j=0;j<surfaces.Count;j++) {
            Surface f=surfaces[j];
            if(!f.special) continue;
            float t=s.railTime*1.55f+j*2.4f;
            Vector2 pos=f.origin;
            switch(s.levelId) {
                case 2:
                    f.mark.transform.localPosition=new Vector2((Mathf.Repeat(t*.38f,1)-.5f)*f.width*(pos.y>2?-1:1),.18f);
                    break;
                case 3:
                    f.mark.transform.localPosition=Vector2.up*(.24f+.14f*Mathf.Sin(t*4));
                    break;
                case 4:
                    pos+=new Vector2(1.1f*Mathf.Sin(t),.36f*Mathf.Pow(Mathf.Sin(t),2));
                    break;
                case 9 when j%3==1:
                case 10 when j%2==0:
                case 6:
                    float pulse=Mathf.Sin(t);
                    f.solid.enabled=pulse>-.56f || s.reflect>0 || s.freeze>0;
                    f.tile.color=new Color(1,1,1,f.solid.enabled?1:.23f);
                    f.mark.color=f.solid.enabled?Color.white:Ink("F8699A");
                    break;
                case 9 when j%3==2:
                case 10:
                case 8:
                    pos+=new Vector2(1.75f*Mathf.Cos(t),.65f*Mathf.Sin(t));
                    break;
            }
            f.delta=pos-(Vector2)f.root.position;
            f.root.position=pos;
            anchors[j]=pos+Vector2.up;
        }
    }
    void Terrain(int i,ref Vector2 v,Vector2 pos,RaycastHit2D hit,InputFrame frame,float dt)
    {
        if(Blizzard || flight || s.bonus>0) return;
        if(s.levelId==9 && Mathf.Abs(pos.x)<1.25f && pos.y>.6f && pos.y<34)
            v.y=Mathf.MoveTowards(v.y,6.5f,38*dt);
        if(s.levelId==10 && pos.x>exit-19 && pos.y>1) v.y+=dt*13;
        if(!hit || v.y>.2f) return;
        foreach(var floor in surfaces) {
            if(floor.solid!=hit.collider) continue;
            if(!floor.special) break;
            switch(s.levelId) {
                case 2: v.x+=floor.origin.y>2?-2.8f:2.8f; break;
                case 3: if(s.freeze<=0) { v.y=13.5f; Tone(.73f); } break;
                case 9: case 10: case 4: case 8: if(!Blizzard) bodies[i].position+=floor.delta; break;
                case 7: if((frame.held&16)!=0) { v.y=14; Tone(1.4f); } break;
            }
            break;
        }
    }
}
