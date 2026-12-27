using UnityEngine;
using System.Collections.Generic;

public partial class KnotGame
{
    // Contiguous sections retain individual anchors for portals and enemy patrols.
    static readonly int[][] walks={
        new[]{1,4,10,14},new[]{1,7,13,18},new[]{13,17},new[]{1,4,19,23},
        new[]{10,14,39,43},new[]{41,45,29,32},new[]{38,40},new[]{1,4,43,49},
        new[]{6,8,21,23},new[]{31,36,49,51}
    };
    readonly List<SpriteRenderer> traps=new();
    Sprite thorns, masonry;
    void Stonework()
    {
        masonry=Effect(1024,128,(px,py)=>{
            float x=(px+.5f)*.1875f,y=(py+.5f)*.1875f;
            float dx=Mathf.Abs(x%48-24),dy=Mathf.Abs(y-12);
            float light=.16f+.19f*Mathf.PerlinNoise(x*.15f,y*.34f);
            float rune=dx+dy;
            if(y<1 || y>22.8f) light=.99f;
            else if(y<3) light=.88f-y*.11f;
            else if(dy>8.5f || dx>23.6f) light=.04f;
            else if(dy>7.8f || dx>22.8f) light=.76f;
            else if(Mathf.Abs(rune-6)<.53f || rune<2 || dy<.4f && dx>9 && dx<19) light=.98f;
            else if(Mathf.Abs(rune-4.2f)<.35f || Mathf.Abs(dy-3*Mathf.Sin(dx*.35f))<.42f && dx>9) light=.62f;
            return Color.Lerp(new Color(.08f,.055f,.16f),Color.white,light);
        });
        thorns=Effect(480,320,(px,py)=>{
            float x=(px+.5f)*.25f,y=(py+.5f)*.25f;
            int blade=px/160;
            float h=blade==1?80:64;
            float t=(80-y)/h;
            float local=x%40-20+(1-blade)*t*6;
            float width=(1-t)*19;
            if(t>=1 || Mathf.Abs(local)>width) return Color.clear;
            float facet=local/Mathf.Max(.1f,width);
            if(Mathf.Abs(facet)>.86f) return new Color(.43f,.09f,.26f);
            float glow=facet<-.56f?.92f:facet<-.1f?.65f:facet<.44f?.27f:.05f;
            if(Mathf.Abs(local+width*.1f)<1.3f || Mathf.Abs(t-.48f-facet*.15f)<.022f) glow=1;
            var baseColor=Color.Lerp(new Color(.44f,.025f,.26f),new Color(1,.22f,.22f),t);
            return Color.Lerp(baseColor,new Color(1,.92f,.65f),glow*.82f+t*t*.48f);
        });
    }
    bool Promenade(int index)
    {
        var spans=walks[s.levelId-1];
        for(int i=0;i<spans.Length;i+=2)
            if(index>=spans[i] && index<=spans[i+1]) return true;
        return false;
    }
    void DressWalks()
    {
        if(!thorns) Stonework();
        var spans=walks[s.levelId-1];
        for(int j=0;j<spans.Length;j+=2) {
            var a=surfaces[spans[j]]; var b=surfaces[spans[j+1]];
            float min=Mathf.Min(a.origin.x,b.origin.x)-a.width*.5f;
            float width=Mathf.Abs(a.origin.x-b.origin.x)+a.width;
            float y=a.origin.y;
            for(int i=spans[j];i<=spans[j+1];i++) {
                var f=surfaces[i];
                f.solid.size=new Vector2(f.width+.015f,.18f);
                var scale=f.tile.transform.localScale;
                f.tile.transform.localScale=new Vector3(scale.x*1.1f,scale.y,1);
                var stone=Shape("Friso",f.origin-Vector2.up*.15f,f.width/8,.31f,palettes[s.levelId-1],2);
                stone.sprite=masonry;
                if((s.levelId==1 || s.levelId==2 || s.levelId==7) && (i-spans[j])%4==2) {
                    var plant=Decorate("Jardín",f.origin,2.5f+i%3*.7f,(i+j+s.levelId)%5==0?shrine:tree,-5);
                    plant.GetComponent<SpriteRenderer>().flipX=i%4<2;
                    plant.GetComponent<SpriteRenderer>().color=Color.Lerp(Color.white,Ink(palettes[s.levelId-1]),.55f);
                }
            }
            var centre=new Vector2(min+width/2,y);
            Shape("Calzada",centre-Vector2.up*.15f,width,.3f,"302642",1);
            Shape("Borde",centre,width,.031f,"FFE5BA",3);
            int count=width>=19 || s.levelId>=7?2:1;
            for(int i=0;i<count;i++) {
                var p=new Vector2(min+width*(i+1)/(count+1),y);
                AddSpikes(p);
            }
        }
    }
    void AddSpikes(Vector2 p)
    {
        Shape("Base",p,1.65f,.16f,palettes[s.levelId-1],3);
        Shape("Ascua",p,1.55f,.073f,"D82C42",4);
        for(int k=-1;k<=1;k+=2) Shape("Remache",p+Vector2.right*k*.78f,.17f,.17f,"FFD27F",4).sprite=prism;
        var spike=Shape("Espinas",p,1,1,"FFFFFF",4);
        spike.sprite=square;
        spike.color=Color.clear;
        for(int k=-1;k<=1;k++){
            var point=Shape("Púa",default,.92f,k==0?1:.81f,"FFFFFF",4);
            point.sprite=Blade(s.levelId-1);
            point.transform.SetParent(spike.transform,false);
            point.transform.localPosition=new Vector2(.54f*k,k==0?0:-.095f);
        }
        var pivot=new GameObject("Mecanismo").transform;
        pivot.SetParent(world.transform); pivot.position=p;
        spike.transform.SetParent(pivot,true);
        traps.Add(spike);
    }
    float Height(int j)=>.08f+.82f*Mathf.SmoothStep(0,1,Mathf.Clamp01(.5f+1.8f*Mathf.Sin(s.foeTime*(1.55f+.13f*s.levelId)+j*2.7f)));
    void Spikes(bool simulate)
    {
        for(int j=0;j<traps.Count;j++) {
            var tr=traps[j].transform;
            float h=s.arena ? (Full ? 0 : BridgeSpikes(s.weatherTime,j)) : Height(j);
            var foot=tr.parent.position;
            if(!simulate) {
                tr.localScale=new Vector3(1,h,1);
                tr.localPosition=Vector3.up*(h*.5f);
                continue;
            }
            if(h<.3f) continue;
            for(int i=0;i<party;i++) {
                Vector2 d=s.position[i]-(Vector2)foot;
                if(Mathf.Abs(d.x)<.91f && d.y>=0 && d.y<h+.46f)
                    Damage(i,Mathf.Sign(d.x));
            }
        }
    }
}
