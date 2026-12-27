using System.Collections.Generic;
using UnityEngine;

public partial class KnotGame
{
    AtlasPlan plan;
    sealed class Plate {
        public AtlasPlan.Layer source;
        public SpriteRenderer image;
    }
    readonly List<SpriteRenderer> wind=new();
    readonly List<Plate> plates=new();
    readonly List<SpriteRenderer> liveArt=new();
    readonly List<SpriteRenderer> lamps=new();

    // Keep only nearby 40 m tiles decoded. In particular, never allocate one GPU image
    // for the whole 234 x 97 m storm map on WebGL.
    SpriteRenderer PaintLayer(AtlasPlan.Layer p,int order)
    {
        var file=Resources.Load<TextAsset>(plan.folder+p.file);
        var tex=new Texture2D(2,2,TextureFormat.RGBA32,false);
        tex.wrapMode=TextureWrapMode.Clamp;
        tex.filterMode=FilterMode.Bilinear;
        tex.LoadImage(file.bytes,true);
        Resources.UnloadAsset(file);
        var sr=Shape(p.kind??"Paisaje",plan.Local(p.x,p.y),p.w/tex.width,p.h/tex.height,"FFFFFF",order);
        sr.sprite=Sprite.Create(tex,new Rect(0,0,tex.width,tex.height),Vector2.one*.5f,1,0,SpriteMeshType.FullRect);
        return sr;
    }
    static void RemoveLayer(SpriteRenderer sr)
    {
        if(!sr) return;
        Destroy(sr.sprite.texture);
        Destroy(sr.sprite);
        Destroy(sr.gameObject);
    }
    void ClearAtlas()
    {
        foreach(var tile in plates) RemoveLayer(tile.image);
        foreach(var sr in liveArt) RemoveLayer(sr);
        liveArt.Clear(); plates.Clear(); lamps.Clear(); wind.Clear(); plan=null;
    }
    void AtlasLandscape()
    {
        foreach(var p in plan.tiles) plates.Add(new Plate{source=p});
        foreach(var p in plan.parts) {
            var sr=PaintLayer(p,-1);
            liveArt.Add(sr);
            if(p.kind=="m" || p.kind=="e"){
                var f=surfaces.Find(a=>a.origin==plan.Local(p.x,p.y+1));
                sr.transform.SetParent(f.root,true);
                f.tile=sr;
            }
        }
        foreach(var light in plan.lights){
            var sr=Shape("Luz "+light.kind,plan.Local(light.x,light.y),1,1,light.color,-2);
            sr.sprite=light.kind=="astro" || light.kind=="ring"?dial:halo;
            lamps.Add(sr);
        }
        if(s.levelId==9) for(int i=0;i<48;i++){
            var spark=Shape("Hebra",default,.092f,.49f,i%3==0?"FFF8CC":"FFCA7E",-2);
            spark.sprite=prism;
            wind.Add(spark);
        }
        transform.position=new Vector3(s.position[0].x,s.position[0].y+1,-10);
        UpdateAtlasArt(0);
    }
    void UpdateAtlasArt(float time)
    {
        MechanismArt(time);
        for(int j=0;j<wind.Count;j++) {
            float y=Mathf.Repeat(time*5.2f+j*1.397f,67)-27;
            wind[j].enabled=y<26 || Full;
            wind[j].transform.position=new Vector2(1.53f*Mathf.Sin(y*.6f+j*2.09f),y);
        }
        Vector2 centre=transform.position;
        foreach(var tile in plates) {
            var p=tile.source;
            Vector2 d=plan.Local(p.x,p.y)-centre;
            float margin=tile.image?11:5;
            bool near=Mathf.Abs(d.x)<p.w*.5f+view.orthographicSize*view.aspect+margin &&
                      Mathf.Abs(d.y)<p.h*.5f+view.orthographicSize+margin;
            if(near && !tile.image) tile.image=PaintLayer(p,-32);
            else if(!near && tile.image) { RemoveLayer(tile.image); tile.image=null; }
        }
        for(int j=0;j<lamps.Count;j++) {
            var a=plan.lights[j];var sr=lamps[j];
            float wave=Mathf.Sin(time*2+j*2.39f);
            if(a.kind=="astro" || a.kind=="ring") sr.transform.rotation=Quaternion.Euler(0,0,time*(a.x>plan.w*.5f?-12:12));
            var c=sr.color;c.a=.21f+.08f*wave;
            if(a.kind=="pulse") c.a+=.47f*Mathf.Pow(Mathf.Max(0,Mathf.Cos(time*3.4f-a.x*.13f)),12);
            if(a.kind=="astro" && s.levelId==9) {
                int index=System.Array.FindIndex(targets,p=>p.x==a.x-plan.ox && Mathf.Abs(p.y+plan.oy+4.78f-a.y)<.1f);
                if(index>=0 && (s.nodes&(1<<index))!=0) c.a+=.48f;
            }
            sr.color=c;
            sr.transform.localScale=Vector3.one*a.size*(2+.23f*wave);
        }
    }
    void AtlasView(Vector2 mid,Vector2 separation)
    {
        float h=view.orthographicSize=Mathf.Max(7f,10/view.aspect,Mathf.Abs(separation.y)*.5f+3,
            (Mathf.Abs(separation.x)*.5f+4)/view.aspect);
        Vector2 at=Vector2.Lerp(transform.position,mid+Vector2.up*1.3f,1-Mathf.Exp(-9*Time.deltaTime));
        float w=Mathf.Min(h*view.aspect,plan.w*.5f);
        h=Mathf.Min(h,plan.h*.5f);
        transform.position=new Vector3(Mathf.Clamp(at.x,w-plan.ox,plan.w-w-plan.ox),
            Mathf.Clamp(at.y,h-plan.oy,plan.h-h-plan.oy),-10);
    }
    void PlaceChapter()
    {
        foreach(var f in plan.floors) {
            Vector2 p=plan.Local(f.x,f.y);
            Rock(p.x,p.y,f.w);
            if(f.node<0) continue;
            int j=f.node;
            targets[j]=p+Vector2.up*1.22f;
            glows[j]=Shape("Luz de nodo",targets[j],3,3,"FFAD36",1);
            glows[j].sprite=halo;
            nodes[j]=Shape("Nodo",targets[j],.85f,.85f,"FFFFFF",3);
            nodes[j].sprite=crystal;
        }
        InstallLifts();
        var end=plan.route[plan.route.Length-1];
        exit=end.x;finishHeight=end.y;
        gate=Shape("Salida",new Vector2(exit,finishHeight+1.46f),2.95f,2.95f,"724183",1);
        gate.sprite=arch;
        Decorate("Santuario",new Vector2(exit,finishHeight),3.7f,shrine,-1);
        if(s.levelId==4 || s.levelId==7){
            var bonusGate=Shape("Bonus",targets[0],2.4f,2.4f,"FF74BA");
            bonusGate.sprite=arch;Vortex(bonusGate);
        }
        foreach(var point in plan.spikes) AddSpikes(plan.Local(point.x,point.y));
    }
}
