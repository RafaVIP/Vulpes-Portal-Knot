using UnityEngine;

public partial class KnotGame
{
    static string WeaveColor(int hero) => hero==0?"CF8BFF":hero==1?"69FFC0":"88EFFF";
    float swapLeft;
    int nextSpirit;
    const float PunchDuration=.88f;
    float PassageTime => s.elapsed-(s.transition>0?PunchDuration:0);
    bool Punching => s.transition>0 && PassageTime<0;
    bool LitGate => GateStage(s)==ExitStage.Crossing || GateStage(s)==ExitStage.Boss;
    readonly SpriteRenderer[,] cuff=new SpriteRenderer[2,5];
    Sprite fist;
    void MakeSpirit()
    {
        swapLeft=0;
        if(!fist) fist=Effect(64,64,(x,y)=>{
            float r=new Vector2(x-32,y-32).magnitude;
            if(r>31) return Color.clear;
            if(r>27) return Ink("281A38");
            if(y<25 && x%13<2) return Ink("845578");
            return Color.Lerp(Color.white,Ink("AC819F"),y/67f);
        });
        for(int i=0;i<party;i++) {
            for(int k=0;k<5;k++) cuff[i,k]=Shape("Muñequera",default,1,1,"FFFFFF",k<2?10:7);
            cuff[i,3].sprite=fist;
        }
    }
    void SpiritTick(float dt)
    {
        if(swapLeft<=0) return;
        swapLeft=Mathf.Max(0,swapLeft-dt);
        if(swapLeft<=.19f && portrait!=nextSpirit) {
            SelectHero(nextSpirit);
            if(FreeExplore) System.Array.Clear(s.cooldown,0,4);
        }
    }
    static void ThreadSegment(SpriteRenderer sr,Vector2 from,Vector2 to,float width,Color tint)
    {
        var d=to-from;
        sr.transform.position=(from+to)*.5f;
        sr.transform.rotation=Quaternion.Euler(0,0,Bearing(d));
        sr.transform.localScale=new Vector3(d.magnitude+.012f,width,1);
        sr.color=tint;
    }
    // Step back when fast travel or a dash places the hero inside the arch.
    float PunchStance(float side)
    {
        float distance=Mathf.Abs(gate.transform.position.x-bodies[0].position.x);
        return -side*Mathf.Max(0,1.85f-distance)*Mathf.SmoothStep(0,1,s.elapsed/.24f);
    }
    void DrawSpirit()
    {
        for(int i=0;i<party;i++) {
            int h=Hero(i);
            var skin=skins[i];
            var art=skin.transform;
            var tint=Ink(WeaveColor(h));
            bool striking=Punching && i==0;
            bool visible=s.transition==0 && !s.campaignComplete || striking;
            for(int k=0;k<5;k++) cuff[i,k].enabled=visible && (k<2 || striking);
            if(!visible) continue;
            Vector2 target=gate.transform.position;
            float side=skin.flipX?-1:1;
            Vector2 dir=Vector2.right*side;
            Vector2 wrist=art.TransformPoint(new Vector3(side*(h==2?.21f:.14f),h==2?-.09f:-.105f));
            if(CastingLink(i)) {
                dir=s.castAxis;
                wrist=bodies[i].position+LinkPalm(CurrentGlove,s.castSide)-dir*.095f;
            }
            if(striking) {
                float t=s.elapsed;
                float wind=Mathf.SmoothStep(0,1,t/.21f);
                float hit=Mathf.SmoothStep(0,1,(t-.21f)/.15f);
                float back=Mathf.SmoothStep(0,1,(t-.60f)/.28f);
                float thrust=(hit*1.3f-wind*.3f)*(1-back);
                side=bodies[i].position.x>target.x?-1:1;
                skin.flipX=side<0;
                skin.sprite=cast[h];
                art.localScale=Vector3.one*1.73f;
                art.localRotation=Quaternion.Euler(0,0,-side*thrust*13);
                art.localPosition=new Vector3(PunchStance(side)+side*.18f*thrust,.345f-.09f*wind*(1-hit),0);
                Vector2 shoulder=(Vector2)art.position+new Vector2(side*.06f,-.09f);
                dir=(target-shoulder).normalized;
                float length=Mathf.Min(.74f,Vector2.Distance(target,shoulder)*.62f);
                wrist=shoulder+dir*Mathf.LerpUnclamped(.22f,length,thrust);
                ThreadSegment(cuff[i,2],shoulder,wrist,.145f,Ink(h==0?"703C94":h==1?"37223E":"1B4876"));
                cuff[i,3].transform.position=wrist+dir*.105f;
                cuff[i,3].transform.localScale=Vector3.one*.245f;
                cuff[i,3].color=Color.Lerp(tint,Color.white,.55f);
                cuff[i,4].enabled=t>.34f && t<.74f;
                ThreadSegment(cuff[i,4],wrist,Vector2.Lerp(wrist,target,Mathf.SmoothStep(0,1,(t-.34f)/.24f)),.043f,tint);
            }
            Vector2 across=new Vector2(-dir.y,dir.x)*.071f+dir*.023f;
            for(int k=0;k<2;k++) {
                var centre=wrist-dir*(k*.048f);
                ThreadSegment(cuff[i,k],centre-across,centre+across,.028f,k==0?tint:Color.Lerp(tint,Color.white,.5f));
            }
            if(solo && swapLeft>0) {
                var color=skin.color;
                color.a*=1-Mathf.Sin(swapLeft/.38f*Mathf.PI);
                skin.color=color;
            }
        }
    }
}
