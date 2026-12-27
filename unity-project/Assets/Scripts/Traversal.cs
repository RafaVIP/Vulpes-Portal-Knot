using System.Collections.Generic;
using UnityEngine;

public partial class KnotGame
{
    static readonly string[] lessons={
        "Salta entre islas y reúne los dos rombos",
        "Las cintas de bambú empujan en dos direcciones",
        "Los pistones dorados te lanzan hacia arriba",
        "Cruza los péndulos y toca los nodos",
        "Deslízate cuesta abajo y frena antes del borde",
        "Cruza los espejos cuando brillen",
        "Mantén el salto sobre los trampolines para rebotar",
        "Viaja en los rieles y salta cuando se acerquen",
        "Sube con las corrientes y recoge los nodos",
        "El vórtice reduce la gravedad cerca de las torres"
    };
    static readonly string[] palettes={"B289FF","8DE39F","FFA647","54E3C7","9CEBFF","B59BFF","CDF276","FF85D8","FFD184","F77168"};
    sealed class Surface
    {
        public Vector2 origin,delta;
        public Transform root;
        public BoxCollider2D solid;
        public SpriteRenderer tile,mark;
        public string kind;
        public float travel;
        public Transform[] ropes;
        public Vector2 pulley;
        public bool special;
        public float width;
    }
    readonly List<Surface> surfaces=new();
    readonly Sprite[] ledges=new Sprite[10];
    // Sample in design units so the surface and its one-way collider keep their alignment.
    static Sprite CarveLedge(int biome)
    {
        Color trim=Ink(palettes[biome]),shadow=Ink("120F27"),bronze=Ink("AD764A");
        Color gleam=Color.Lerp(trim,Color.white,.72f);
        Color body=Color.Lerp(shadow,trim,.18f);
        bool metal=biome==2 || biome==7;
        return Effect(768,240,(px,py)=>{
            float x=(px+.5f)/6,y=(py+.5f)/6;
            float edge=Mathf.Min(x,128-x);
            float u=Mathf.Abs(x-64);
            float cell=Mathf.Abs(x%16-8);
            float facet=Mathf.Abs(x%32-16);
            float depth=biome switch {
                1=>14+Mathf.Max(0,6-cell*2)+2*Mathf.Cos(x*.39f),
                2=>18+(facet<6?10:facet<10?5:0),
                3=>11+Mathf.Sqrt(Mathf.Max(0,1-u*u/4096))*19,
                4=>14+(8-cell)*(1.45f+.93f*Mathf.Sin(Mathf.Floor(x/16)*4)),
                5=>30-facet,
                6=>13+10*Mathf.Abs(Mathf.Sin(x*Mathf.PI/32)),
                7=>facet<12?22:9,
                8=>32-u*.33f+2*Mathf.Cos(u*.32f),
                _=>15+(8-cell)*1.3f+11*Mathf.Clamp01(1-u/14)
            };
            depth=Mathf.Min(depth,edge*1.5f+5);
            float inside=depth-y;
            if(inside<0) return Color.clear;
            float grain=Mathf.PerlinNoise(x*.48f,y*.85f);
            float seam=Mathf.Min(cell,8-cell);
            // Polished coping, joints, dark bevel and fine brass stringcourse.
            if(y<.64f) return gleam;
            if(y<3.6f) {
                if(cell>7.81f) return body;
                return Color.Lerp(trim,shadow,.11f*y+.22f*grain);
            }
            if(y<4.55f) return shadow;
            if(y<5.15f) return Color.Lerp(bronze,gleam,.54f);
            if(inside<.46f) return trim;
            if(inside<1.28f) return shadow;
            float shade=.08f*grain+.13f*(1-y/depth);
            if(metal) shade+=facet<6?.11f:0;
            if(biome==4 || biome==5) shade+=((x%16)<8?.17f:.04f)+.12f*Mathf.Sin(x*.7f+y*.32f);
            var c=Color.Lerp(shadow,trim,shade);
            if(seam<.24f && y>11) c=shadow;
            if(inside<2.05f) c=Color.Lerp(body,trim,.46f);
            float diamond=facet+Mathf.Abs(y-10.5f);
            if(diamond<2.38f) return diamond<1.12f?gleam:trim;
            if(Mathf.Abs(diamond-3.45f)<.36f) return bronze;
            float band=Mathf.Abs(y-10.5f);
            if(facet>4 && band<.24f) return trim;
            if(facet>5 && band<1.3f && cell<1.2f) return bronze;
            if(metal && Mathf.Abs(facet-5)<.42f && y>13) return bronze;
            if(y>13) {
                float filigree=Mathf.Abs(y-14-(biome==1 || biome==6?
                    4*Mathf.Sin(x*.39f):cell*.9f));
                if(filigree<.34f) return Color.Lerp(trim,bronze,.34f);
                if(cell<.68f && inside<4) return gleam;
            }
            return c;
        });
    }
    void CreateLedges()
    {
        // Other biomes are cached on first visit, keeping the title screen lightweight.
        ledges[0]=island;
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
        if(plan!=null) {
            floor.size=new Vector2(width,.18f);
            string kind=surfaces.Count<plan.floors.Length?plan.floors[surfaces.Count].kind:"lift";
            var authored=new Surface{root=root,origin=root.position,solid=floor,width=width,kind=kind};
            if(kind=="r"){
                float drop=5f;
                root.rotation=Quaternion.Euler(0,0,-Mathf.Atan2(drop,width)*Mathf.Rad2Deg);
                floor.size=new Vector2(Mathf.Sqrt(width*width+drop*drop),.18f);
            }
            if(kind==">" || kind=="<"){
                authored.mark=Shape("Impulso",root.position,.46f,.12f,"E3FFAE",1);
                authored.mark.transform.SetParent(root,true);
            }
            if(kind=="m" && plan.floors[surfaces.Count].pulley>0) {
                authored.pulley=new Vector2(x,plan.floors[surfaces.Count].pulley-plan.oy);
                authored.ropes=new Transform[4];
                for(int i=0;i<4;i++)
                    authored.ropes[i]=Shape("Tirante",authored.pulley,1,1,i<2?"160F26":"C69665",i<2?-4:-3).transform;
            }
            surfaces.Add(authored);
            return;
        }
        if(!ledges[biome]) ledges[biome]=CarveLedge(biome);
        Sprite art=ledges[biome];
        float h=width/art.bounds.size.x;
        var tile=Shape("Plataforma",new Vector2(x,top-h*(biome==0?.335f:.47f)),h,h,"FFFFFF",0);
        tile.sprite=art;
        tile.transform.SetParent(root,true);
        var mark=Shape("Glifo",new Vector2(x,top+.12f),.15f,.15f,palettes[biome],2);
        mark.sprite=prism;
        mark.transform.SetParent(root,true);
        mark.enabled=special && biome!=0;
        mark.transform.localScale=Vector3.one*.22f;
        surfaces.Add(new Surface{root=root,origin=root.position,solid=floor,tile=tile,mark=mark,width=width,special=special});
    }
    void MoveSurfaces()
    {
        if(plan!=null){ MoveAtlas(); return; }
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
        if(plan!=null) { ChapterTerrain(i,ref v,hit,frame); return; }
        if(s.levelId==9 && Mathf.Abs(pos.x)<1.25f && pos.y>.6f && pos.y<34)
            v.y=Mathf.MoveTowards(v.y,6.5f,38*dt);
        if(!s.arena && s.levelId==10 && pos.x>exit-19 && pos.y>1) v.y+=dt*13;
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
