using System.Collections.Generic;
using UnityEngine;

public partial class KnotGame
{
    Material relief, current, flame;
    Sprite organBowl;
    readonly Sprite[] blades=new Sprite[10], borders=new Sprite[10];
    readonly List<(SpriteRenderer piece,Vector2 start,float born,int index)> rubble=new();
    readonly List<Rect> brazierBounds=new(10);
    readonly List<SpriteRenderer> coals=new();

    void PrepareDetail()
    {
        if(relief) return;
        var shader=Resources.Load<Shader>("AtlasDetail");
        relief=new Material(shader);
        current=new Material(shader);
        flame=new Material(shader);
        current.SetFloat("_Mode",1);
        flame.SetFloat("_Mode",2);
    }

    // Biomes: petals, bamboo, furnace teeth, hooks, ice, mirror, saws, rails, thread, horns.
    Sprite Blade(int n)
    {
        if(blades[n]) return blades[n];
        Color metal=Ink(palettes[n]),hot=Ink("FF5843"),shade=Ink("180F29");
        blades[n]=Effect(192,320,(x,y)=>{
            float t=(y+.5f)/320, u=(x+.5f)/96-1;
            float bend=n switch {0=>.17f,3=>.37f,7=>-.23f,9=>-.42f,_=>0};
            u+=bend*(1-t)*(1-t);
            float w=n switch {
                0=>.87f*Mathf.Sin(t*2.62f),1=>Mathf.Min(.66f,t*2)+.08f*Mathf.Cos(25*t),
                2=>Mathf.Min(.93f,t*1.6f)+.065f*Mathf.Sin(26*t),3=>.85f*Mathf.Sqrt(t),
                4=>t*(.83f+.11f*Mathf.Sin(11*t)),5=>Mathf.Min(1.38f*t,1.8f-1.4f*t),
                6=>t*(.94f-.31f*Mathf.Repeat(6*t,1)),7=>Mathf.Min(.72f,t*2.5f),
                8=>.61f*t+.17f*Mathf.Abs(Mathf.Sin(t*10)),_=>1.34f*t-.4f*t*t};
            if(Mathf.Abs(u)>w) return Color.clear;
            float f=u/Mathf.Max(.01f,w);
            var c=Color.Lerp(shade,metal,f<-.65f?.98f:f<0?.63f:f<.73f?.21f:.72f);
            if(Mathf.Abs(f)<.085f || Mathf.Abs(t-.74f+.12f*Mathf.Abs(f))<.024f) c=hot;
            if(Mathf.Abs(f)>.93f || t<.15f) c=Color.Lerp(metal,Color.white,.78f);
            return c;
        });
        return blades[n];
    }

    void DressTerrain()
    {
        initialAtlasFrame=true;
        int n=s.levelId-1;
        if(!borders[n]){
            Color edge=Ink(palettes[n]),dark=Ink("20182D");
            borders[n]=Effect(512,64,(x,y)=>{
                float u=Mathf.Abs(x-256),v=Mathf.Abs(y-32);
                float d=u+v;
                float grain=Mathf.PerlinNoise(x*.034f,y*.14f);
                Color c=Color.Lerp(dark,edge,.18f+.23f*grain);
                if(y<7 || d<13 || Mathf.Abs(d-24)<3) return Color.Lerp(edge,Color.white,.62f);
                if(x<5 || y>57) return dark;
                if(v<2 || Mathf.Abs(v-12)<2 && u<165 || u>222 && Mathf.Abs(v-(u-222)*.7f)<3) return edge;
                return c;
            });
        }
        foreach(var f in surfaces){
            if(f.kind is "e" or "lift" or "j" or ">" or "<") continue;
            var band=Shape("Incrustación",default,1,1,"FFFFFF",0);
            band.sprite=borders[n];
            band.drawMode=SpriteDrawMode.Tiled;
            band.size=new Vector2(f.solid.size.x*5,1);
            band.transform.localScale=new Vector3(.2f,.2f,1);
            band.transform.SetParent(f.root,false);
            band.transform.localPosition=Vector2.down*.108f;
        }
        foreach(var tip in plan.teeth){
            var tooth=Shape("Colmillo",plan.Local(tip.x,tip.y-.7f),.96f,1.4f,"FFFFFF",-3);
            tooth.sprite=Blade(n);
        }
        var mouths=new HashSet<Vector2>();
        foreach(var g in plan.gates){
            if(g.kind=="D" && (s.levelId==8 && g.x==94 || s.levelId==9 && g.x==86)) {
                var p=plan.Local(g.x,g.y);
                for(int j=0;j<8;j++) {
                    var ice=Shape("Barrera de escarcha",p+Vector2.up*(.41f+j*.81f),1.85f,.87f,"72DAFF",1);
                    ice.sprite=prism;
                }
                for(int j=-1;j<=1;j++)
                    Shape("Paso de dash",p+Vector2.up*(.56f+j*.19f),1.43f,.068f,"E5FFFF",2);
            }
            if(g.kind!="F") continue;
            if(g.dx!=0) {
                Vector2 step=new Vector2(g.dx,g.h);
                for(int j=1;j<=4;j++) {
                    var mark=Shape("Senda diagonal",plan.Local(g.x,g.y+1)+step*j/5,.16f,.16f,"D9ADFF",1);
                    mark.transform.rotation=Quaternion.Euler(0,0,45);
                }
            }
            mouths.Add(plan.Local(g.x,g.y));
            mouths.Add(plan.Local(g.x+g.dx,g.y+g.h));
        }
        var sanctuary=new Vector2(exit,finishHeight);
        foreach(var p in mouths){
            // The storm shaft ends at the sanctuary. Its own frame represents both endpoints.
            if((p-sanctuary).sqrMagnitude<.001f) continue;
            var sr=Shape("Umbral de relevo",p+Vector2.up*1.03f,1.49f,2.07f,"C176FF",1);
            sr.sharedMaterial=current;
        }
        if(s.levelId is not (1 or 3 or 10)) return;
        bool dawn=s.levelId==1, eclipse=s.levelId==10;
        flame.SetFloat("_Mode",dawn?2:eclipse?4:3);
        foreach(var l in plan.lights){
            if(!IsBrazier(s.levelId,l)) continue;
            Vector2 p=plan.Local(l.x,l.y);
            float k=eclipse?2.1f:dawn?1.12f:1;
            if(eclipse) p.y+=l.color=="ff6fc3"?.20f:-.08f;
            else {
                // The atlas places the light at 68% of the prop's original height.
                foreach(var f in plan.floors)
                    if(Mathf.Abs(f.x-l.x)<=f.w*.5f && l.y>f.y && l.y-f.y<1.6f)
                        k=(l.y-f.y)/(dawn?.972f:1.36f);
                if(dawn) p.y-=.03f;
            }
            // Organ pipes baked into N10 cover the two bowls beside the lower gate.
            if(eclipse && l.y<11 && l.color=="f57aff"){
                // Match the 51% base crop in docs/atlas/paint.js.
                if(!organBowl){
                    var art=DecorationSprite(25);
                    var rect=art.rect;
                    float pixels=rect.height;
                    rect.height=Mathf.Round(pixels*.51f);
                    organBowl=Sprite.Create(art.texture,rect,new Vector2(.5f,0),pixels,0,SpriteMeshType.FullRect);
                }
                var bowl=Shape("Brasero del órgano",plan.Local(l.x,l.y-2.16f),3,3,"FFFFFF",-1);
                bowl.sprite=organBowl;
            }
            var fire=Shape(dawn?"Llama del alba":eclipse?"Fuego del eclipse":"Llama de fragua",p+Vector2.up*.1f*k,1.05f*k,.97f*k,"FFFFFF",0);
            fire.sharedMaterial=flame;
            // Keep the bowl and full flame envelope clear, excluding drifting sparks.
            Vector2 centre=fire.transform.position;
            float halfWidth=k*(dawn?.75f:.82f);
            brazierBounds.Add(Rect.MinMaxRect(centre.x-halfWidth,centre.y-1.5f*k,
                centre.x+halfWidth,centre.y+.5f*k));
            // Per-sprite phase travels with the vertex data, even when batched in WebGL.
            fire.color=new Color(Mathf.Repeat(l.x*.137f+l.y*.219f,1),1,1,1);
            for(int j=0;j<4;j++){
                var spark=Shape("Pavesa",p,.064f,.105f,dawn?"FFB1FF":eclipse?"FF80CC":"FFDB68",1);
                spark.sprite=ember;
                spark.transform.SetParent(fire.transform,true);
                coals.Add(spark);
            }
        }
    }

    static bool IsBrazier(int level,AtlasPlan.Light light)=>level switch {
        1=>light.color=="BC66FF",
        3=>light.color=="FF9027",
        10=>light.color is "f57aff" or "ff6fc3",
        _=>false
    };

    void Shatter(Vector2 centre,float height,float time)
    {
        for(int j=0;j<36;j++){
            float side=j%2==0?-1:1;
            var p=centre+new Vector2(side*(.15f+.24f*Mathf.Sin(13*j)),height*((j+.5f)/36-.5f));
            var shard=Shape("Esquirla de jade",p,.32f,.57f,j%3==0?"D9FFAB":j%3==1?"43FFAC":"26A989",3);
            shard.sprite=prism;
            rubble.Add((shard,p,time,j));
        }
    }
    void AnimateFire(float time)
    {
        if(coals.Count==0) return;
        flame.SetFloat("_Clock",time);
        float speed=s.levelId==3?1.42f:s.levelId==10?.78f:1;
        for(int j=0;j<coals.Count;j++){
            float u=Mathf.Repeat(time*speed*(.71f+.08f*(j%4))+j*.618f,1);
            var sr=coals[j];
            sr.transform.localPosition=new Vector2(.19f*Mathf.Sin(j*17+u*6),u*.89f);
            var c=sr.color;c.a=Mathf.SmoothStep(0,1,u*6)*(1-u*u);sr.color=c;
        }
    }
    void AnimateDetail(float time)
    {
        AnimateFire(Time.time);
        for(int j=rubble.Count-1;j>=0;j--){
            var r=rubble[j];
            float t=time-r.born;
            if(t>=.82f || t<0){ Destroy(r.piece.gameObject);rubble.RemoveAt(j);continue; }
            float side=r.index%2==0?-1:1;
            var tr=r.piece.transform;
            tr.position=r.start+new Vector2(side*t*(1.7f+r.index%5),t*(1+r.index%4-10*t));
            tr.rotation=Quaternion.Euler(0,0,r.index*137+side*t*390);
            float scale=(1-Mathf.SmoothStep(0,1,t/.82f))*(.75f+.16f*(r.index%4));
            tr.localScale=new Vector3(.35f,.69f,1)*scale;
        }
    }
}
