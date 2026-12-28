using System.Collections.Generic;
using UnityEngine;

public partial class KnotGame
{
    AtlasPlan plan;
    SpriteRenderer sprintMouth;
    Texture2D survey;
    sealed class Plate {
        public AtlasPlan.Layer source;
        public SpriteRenderer image;
    }
    readonly List<SpriteRenderer> wind=new();
    readonly List<SpriteRenderer> reflections=new();
    readonly List<Transform> clockHands=new();
    readonly List<Plate> plates=new();
    readonly List<SpriteRenderer> liveArt=new();
    readonly List<SpriteRenderer> lamps=new();

    // Keep only nearby 20 m tiles decoded. In particular, never allocate one GPU image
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
        // Bind each streamed texture explicitly so batched sprites cannot reuse a neighbouring tile.
        var properties=new MaterialPropertyBlock();
        properties.SetTexture("_MainTex",tex);
        sr.sharedMaterial=relief;
        sr.SetPropertyBlock(properties);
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
        ClearCreatures();
        foreach(var tile in plates) RemoveLayer(tile.image);
        foreach(var sr in liveArt) RemoveLayer(sr);
        if(survey) Destroy(survey);
        survey=null;
        sprintMouth=null;
        brazierBounds.Clear(); coals.Clear(); rubble.Clear();
        liveArt.Clear(); plates.Clear(); lamps.Clear(); wind.Clear(); reflections.Clear(); clockHands.Clear(); plan=null;
    }
    void AtlasLandscape()
    {
        var sheet=Resources.Load<TextAsset>(plan.folder+"survey");
        survey=new Texture2D(2,2,TextureFormat.RGB24,true){
            wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Trilinear
        };
        survey.LoadImage(sheet.bytes,true);
        Resources.UnloadAsset(sheet);
        DressTerrain();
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
        // Keep the moving highlights on the liquid strip, below the traversable ledges.
        if(s.levelId!=6 && s.levelId!=8 && s.levelId!=9) {
            bool lava=s.levelId==3 || s.levelId==10;
            for(int i=0;i<48;i++){
                var streak=Shape("Reflejo",default,1,.034f,lava?"FFCA6C":"DAFFFF",-2);
                streak.sprite=petal;
                reflections.Add(streak);
            }
        }
        if(s.levelId==4){
            for(int j=0;j<2;j++)
                clockHands.Add(Shape("Aguja",default,1,.085f,"FFE69A",-2).transform);
        }
        if(s.levelId==9) for(int i=0;i<48;i++){
            var spark=Shape("Hebra",default,.092f,.49f,i%3==0?"FFF8CC":"FFCA7E",-2);
            spark.sprite=prism;
            wind.Add(spark);
        }
        transform.position=new Vector3(s.position[0].x,s.position[0].y+1,-10);
        MoveAtlas();
        UpdateAtlasArt(s.weatherTime);
    }
    void UpdateAtlasArt(float time)
    {
        MechanismArt(time);
        if(sprintMouth) sprintMouth.enabled=(s.nodes&1)!=0 && (s.rewards&(1<<s.levelId))==0;
        for(int j=0;j<clockHands.Count;j++){
            float a=(j==0?1:4)-time*(j==0?.075f:.9f);
            float length=j==0?1.15f:1.7f;
            var hand=clockHands[j];
            hand.localScale=new Vector3(length,.082f,1);
            hand.rotation=Quaternion.Euler(0,0,a*Mathf.Rad2Deg);
            hand.position=(Vector3)plan.Local(24,35.9f)+hand.right*(length*.5f);
        }
        for(int j=0;j<wind.Count;j++) {
            float y=Mathf.Repeat(time*5.2f+j*1.397f,67)-27;
            wind[j].enabled=y<26 || Full;
            wind[j].transform.position=new Vector2(1.53f*Mathf.Sin(y*.6f+j*2.09f),y);
        }
        Vector2 centre=transform.position;
        float water=-plan.oy;
        for(int j=0;j<reflections.Count;j++){
            var line=reflections[j];
            float x=Mathf.Floor(centre.x/40)*40+Mathf.Repeat(j*13.38f+time*(.43f+j%4*.23f),40);
            x+=40*Mathf.Round((centre.x-x)/40);
            line.enabled=centre.y-water<view.orthographicSize+1 && x>-plan.ox && x<plan.w-plan.ox;
            if(!line.enabled) continue;
            float phase=time*3.1f+j*4.17f;
            line.transform.position=new Vector2(x,water+.13f+.16f*(j%6)+.048f*Mathf.Sin(phase));
            line.transform.localScale=new Vector3(.66f+.47f*Mathf.Sin(phase),.085f,1);
            var tint=line.color;tint.a=.42f+.33f*Mathf.Cos(phase);line.color=tint;
        }
        foreach(var tile in plates) {
            var p=tile.source;
            Vector2 d=plan.Local(p.x,p.y)-centre;
            float margin=tile.image?6:3;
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
            if(a.kind=="ember" || IsBrazier(s.levelId,a)){
                float flicker=Mathf.Sin(6*time+j)+.35f*Mathf.Sin(13*time+2*j);
                sr.transform.position=plan.Local(a.x+.11f*wave,a.y+.16f*flicker);
                c.a+=.08f+.09f*flicker;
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
            void Bracket(float side,float length) {
                if(length<=0) return;
                var centre=p+Vector2.right*side*(f.w-length)*.5f;
                Shape("Cornisa",centre-Vector2.up*.25f,length,.5f,"20182D",0);
                Shape("Ménsula",centre-Vector2.up*.68f,length*1.25f,.12f,palettes[s.levelId-1],0)
                    .transform.rotation=Quaternion.Euler(0,0,side*29);
            }
            Bracket(-1,f.leftLip); Bracket(1,f.rightLip);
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
            // A relay at the forest sprint already has a live opening.
            if(s.levelId==7) {
                sprintMouth=Shape("Sello de sprint",targets[0],1.84f,2.52f,"FF74BA",1);
                sprintMouth.sprite=shock;
            } else {
                var bonusGate=sprintMouth=Shape("Bonus",targets[0],2.4f,2.4f,"FF74BA");
                bonusGate.sprite=arch;Vortex(bonusGate);
            }
            sprintMouth.enabled=false;
        }
        foreach(var point in plan.spikes) AddSpikes(plan.Local(point.x,point.y));
    }
}
