using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using M = KnotGame.MotionKind;

public partial class KnotGame {
    // Atlas order follows the art catalogue, not the order in the campaign.
    static readonly int[] decorRows={0,3,4,5,1,6,7,8,9,2};
    public static int DecorRow(int level,bool arena) => arena && level==3?10:arena && level==10?11:decorRows[level-1];
    public static int DecorationCount => decorCatalog.Length;
    static readonly Sprite[] decorArt=new Sprite[120];
    public static Sprite DecorationSprite(int id) {
        if(decorArt[id]) return decorArt[id];
        int sheet=id/20;
        var texture=Resources.Load<Texture2D>("Decor/Atlas"+sheet);
        for(int k=sheet*20;k<(sheet+1)*20;k++){
            var r=decorCuts[k];
            decorArt[k]=Sprite.Create(texture,new Rect(r.x,texture.height-r.yMax,r.width,r.height),
                Vector2.one*.5f,Mathf.Max(r.width,r.height),0,SpriteMeshType.FullRect);
            decorArt[k].name=decorCatalog[k].name;
        }
        return decorArt[id];
    }

    sealed class Ornament {
        public int id;
        public Vector2 home;
        public SpriteRenderer body,glow,accent;
        public SpriteRenderer[] sparks;
        public Light2D lamp;
        public Color tint;
        public float offset,last=-100,span;
        public bool touching;
        public M kind=>decorCatalog[id].motion;
    }
    readonly List<Ornament> ornaments=new();
    Material decorWind,decorLit;
    static readonly string[] hues={"DA97FF","82EDFF","DF9AFF","FFE0A1","FFC472","B2FF88",
        "FFCF73","E88FFF","8CDEFF","FFE2A4","A5FF99","FF9451"};
    static readonly Vector2[] quarantineSpots={
        new(-9,0),new(-6.5f,0),new(-5,6),new(-3,0),new(-1.4f,3.8f),
        new(1,0),new(3.5f,5.8f),new(4,0),new(6.3f,0),new(9,5)};
    static readonly Vector2[] chapelSpots={
        new(0,9),new(-8.2f,0),new(-4.8f,0),new(8.8f,5),new(-2.3f,0),
        new(-8.7f,5),new(5,0),new(7.2f,0),new(-5.6f,8.4f),new(1,0)};
    Light2D DecorLight(Transform parent,bool ambient,Color tint,float radius) {
        var lamp=new GameObject("Luz de ambiente");
        lamp.transform.SetParent(parent,false);
        var l=lamp.AddComponent<Light2D>();
        l.lightType=ambient?Light2D.LightType.Global:Light2D.LightType.Point;
        l.targetSortingLayers=new[]{SortingLayer.NameToID("MidgroundProps")};
        l.color=tint;l.intensity=ambient?.91f:.23f;
        if(!ambient) l.pointLightOuterRadius=radius;
        return l;
    }
    void PlaceDecorations() {
        ornaments.Clear();
        if(s.bonus>0 || s.chase.stage!=0) return;
        if(!decorWind) decorWind=new Material(Resources.Load<Shader>("Decor/Breeze"));
        if(!decorLit) decorLit=Resources.Load<Material>("Decor/Stone");
        DecorLight(world.transform,true,Color.white,0);
        int row=DecorRow(s.levelId,s.arena);
        int count=s.arena?10:Mathf.Clamp(surfaces.Count/2,10,26);
        for(int i=0;i<count;i++){
            int id=row*10+i%10;
            var entry=decorCatalog[id];
            M m=entry.motion;
            bool hangs=m is M.Swing or M.Lantern or M.Bell or M.Incense or M.Chain or M.Cord or M.Drip or M.Weight;
            bool airborne=m is M.Blizzard or M.Mist or M.Storm or M.Orbit or M.Beacon or M.Float or M.Buoy or M.Wind or M.Cascade;
            float size=entry.span;
            var art=DecorationSprite(id);
            Vector2 foot;
            Transform anchor=world.transform;
            if(row>=10) foot=(row==10?quarantineSpots:chapelSpots)[i];
            else if(s.arena) foot=new Vector2(-9+i*2,i%2==0?0:4);
            else {
                int step=i*(surfaces.Count-1)/count;
                var surface=surfaces[step];
                anchor=surface.root;
                foot=surface.origin+Vector2.right*((i%2==0?-1:1)*surface.width*.27f);
                if(hangs) foot.y+=2.85f;
                else if(airborne) foot.y+=1.65f;
            }
            var home=foot+Vector2.up*(size*art.bounds.size.y*.5f);
            var sr=Shape(entry.name,home,size,size,"FFFFFF",airborne?-4:0);
            sr.sprite=art;sr.sortingLayerName="MidgroundProps";
            sr.transform.SetParent(anchor,true);
            sr.color=new Color(.91f,.88f,.96f,s.arena?.68f:airborne?.75f:.92f);
            sr.sharedMaterial=decorLit;
            if(m is M.Cloth or M.Bonsai or M.Silk or M.Chain or M.Flame or M.DarkFire or M.Mist or M.Hook or M.Leaf or M.Mirror or M.Rail or M.Lens){
                sr.sharedMaterial=decorWind;
                var props=new MaterialPropertyBlock();
                var r=art.rect;
                float w=art.texture.width,h=art.texture.height;
                props.SetVector("_Cell",new Vector4(r.x/w,r.y/h,r.width/w,r.height/h));
                props.SetFloat("_Style",m switch {M.Bonsai=>1,M.Flame or M.DarkFire=>2,M.Hook=>3,M.Leaf=>4,M.Mirror or M.Rail or M.Lens=>5,M.Silk=>6,_=>0});
                props.SetFloat("_Seed",i*2.31f);
                sr.SetPropertyBlock(props);
            }
            if(hangs){
                var cord=Shape("Suspensión",home+Vector2.up*(size*art.bounds.size.y*.5f+1.85f),.024f,3.8f,"644B4A",-2);
                cord.sortingLayerName="MidgroundProps";cord.transform.SetParent(anchor,true);
            }
            if(m==M.Still) continue;
            var o=new Ornament{id=id,home=sr.transform.localPosition,body=sr,offset=i*2.31f,span=size};
            ornaments.Add(o);
            o.tint=Ink(m switch {M.Flame or M.DarkFire or M.Lily or M.Vortex=>"CE87FF",M.Alert or M.Barrel=>"FF754A",
                M.Smoke or M.Lantern or M.Candle or M.Beam or M.Rays or M.Cascade or M.Beacon=>"FFD181",M.Fountain=>"59EAFF",_=>hues[row]});
            SpriteRenderer Detail(Sprite sprite,string name,int order) {
                var a=Shape(name,home,1,1,"FFFFFF",order);
                a.sprite=sprite;a.sortingLayerName="MidgroundProps";a.transform.SetParent(anchor,true);
                return a;
            }
            if(m is M.Flame or M.Lantern or M.Beacon or M.Candle or M.Rose or M.Beam or M.DarkFire or M.Smoke){
                o.lamp=DecorLight(anchor,false,o.tint,size*1.25f);
            }
            if(m is M.Beam or M.Rays || id==109) o.accent=Detail(shaft,"Haz",-1);
            if(m is M.Halo or M.Sphere or M.Vortex or M.Rotor or M.Bell or M.Gong or M.Lily or M.Spin or M.Charge)
                o.accent=Detail(m is M.Gong or M.Bell or M.Lily?arch:dial,"Resonancia",1);
            if(m is M.Tick or M.Needle or M.Arc or M.Gem or M.Weight or M.Hook)
                o.accent=Detail(m==M.Gem?prism:square,"Detalle",1);
            if(m is M.Rope or M.Roll or M.Swing or M.Chain or M.Cloth or M.Silk or M.Vine or M.Cord or M.Vane) continue;
            o.glow=Detail(halo,"Emisión",1);
            int amount=m is M.Cascade or M.Blizzard or M.Mist or M.Steam or M.Fountain or M.Wind?9:4;
            o.sparks=new SpriteRenderer[amount];
            for(int k=0;k<amount;k++){
                var spark=o.sparks[k]=Detail(m switch {
                    M.Blizzard or M.Push=>flake,M.Bonsai or M.Wind=>petal,M.Steam or M.Smoke or M.Incense or M.Vent or M.Mist=>halo,
                    M.Bubble=>bubble,M.Crate or M.Gravel=>square,_=>prism},"Partícula",2);
                if(k==0 && m is M.Wind or M.Blizzard or M.Bonsai or M.Cascade) spark.sortingLayerName="ForegroundFX";
            }
        }
    }
}
