using UnityEngine;

public partial class KnotGame
{
    static string WeaveColor(int hero) => hero==0?"CF8BFF":hero==1?"69FFC0":"88EFFF";
    const float Cord=3.45f;
    bool anchored,anchorHeld;
    Vector2 pin;
    float swingCarry,swapLeft,poisonLeft,threadCharge;
    int nextSpirit;
    const float PunchDuration=.88f;
    float PassageTime => s.elapsed-(s.transition>0?PunchDuration:0);
    bool Punching => s.transition>0 && PassageTime<0;
    bool LitGate => s.bonus>0 || s.campaignComplete || s.transition>0 && s.elapsed>=.58f;
    readonly SpriteRenderer[,] cuff=new SpriteRenderer[2,5];
    SpriteRenderer bead;
    Sprite fist;
    void MakeSpirit()
    {
        anchored=anchorHeld=false;
        swingCarry=swapLeft=poisonLeft=threadCharge=0;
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
        bead=Shape("Ancla",default,.18f,.18f,"FFFFFF",9);
        bead.sprite=prism;
    }
    public static Vector2 Pendulum(Vector2 delta,Vector2 speed,float dt)
    {
        float stretch=delta.magnitude-Cord;
        if(stretch<0) return speed;
        Vector2 outward=delta.normalized;
        float radial=Vector2.Dot(speed,outward);
        // A rope pulls only outwards-moving bodies or takes up excess length.
        return speed-outward*Mathf.Max(0,radial+Mathf.Min(11,stretch*14+dt*10));
    }
    public static Vector2 Sling(Vector2 v,float axis,float tension)
    {
        float sign=Mathf.Abs(axis)>.1f?Mathf.Sign(axis):Mathf.Sign(v.x);
        return new Vector2(Mathf.Clamp(v.x+sign*6*tension,-14,14),Mathf.Max(v.y,9.6f*tension));
    }
    bool ChordReady(Vector2 p) => !NeedsChord || anchored && Mathf.Abs(p.x-pin.x)>1.35f;
    void SwingThread(Vector2 p,Vector2 axis,ref Vector2 v,float dt)
    {
        if(flight || s.bonus>0 || (p-pin).sqrMagnitude>64 && anchored) {
            anchored=false; swingCarry=0; return;
        }
        if(anchorHeld && !anchored) {
            anchored=true;
            pin=p+Vector2.up*Cord;
            threadCharge=0;
            Tone(1.55f);
        }
        if(!anchored) return;
        var delta=p-pin;
        if(!anchorHeld) {
            anchored=false;
            if(threadCharge>.12f) {
                v=Sling(v,axis.x,threadCharge*(poisonLeft>0?.55f:1));
                swingCarry=.38f;
                Tone(1.88f);
            }
            return;
        }
        if(delta.magnitude>Cord-.26f)
            threadCharge=Mathf.Min(1,threadCharge+dt*(.65f+Mathf.Abs(axis.x)));
        v=Pendulum(delta,v,dt);
    }
    void SpiritTick(float dt)
    {
        swingCarry=Mathf.Max(0,swingCarry-dt);
        poisonLeft=Mathf.Max(0,poisonLeft-dt);

        if(swapLeft<=0) return;
        swapLeft=Mathf.Max(0,swapLeft-dt);
        if(swapLeft<=.19f && portrait!=nextSpirit) {
            SelectHero(nextSpirit);
            swingCarry=.22f;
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
        bool pinned=solo && anchored && s.transition==0;
        bead.enabled=pinned;
        bead.transform.position=pin;
        bead.color=Ink(WeaveColor(Hero(0)));
        for(int i=0;i<party;i++) {
            int h=Hero(i);
            var skin=skins[i];
            var art=skin.transform;
            var tint=Ink(poisonLeft>0?"C7F13A":WeaveColor(h));
            bool striking=Punching && i==0;
            bool visible=s.transition==0 && !s.campaignComplete || striking;
            for(int k=0;k<5;k++) cuff[i,k].enabled=visible && (k<2 || striking || k==4 && pinned);
            if(!visible) continue;
            Vector2 target=gate.transform.position;
            float side=skin.flipX?-1:1;
            Vector2 dir=Vector2.right*side;
            Vector2 wrist=art.TransformPoint(new Vector3(side*(h==2?.21f:.14f),h==2?-.09f:-.105f));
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
            } else if(pinned) ThreadSegment(cuff[i,4],wrist,pin,.025f+.015f*threadCharge,tint);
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
    void WeaveHint()
    {
        if(!solo || flight || paused || chart || s.transition!=0 || s.bonus>0 || s.campaignComplete) return;
        string key=usingPad?XboxButton(0,PadFlight):KeyLabel(5);
        string message=poisonLeft>0?"Hilo envenenado  ·  Impulso reducido":anchored?
            "Suelta "+key+" para impulsarte   ·   "+Mathf.RoundToInt(100*threadCharge)+" %":
            NeedsChord && !Full?"Mantén "+key+" y aléjate del ancla para tocar el nodo":
            s.time<9 && !s.arena?"Mantén "+key+" para anclar   ·   Muévete y suelta para saltar":"";
        if(message.Length==0) return;
        var r=new Rect(uiWidth/2-191,uiHeight-81,382,27);
        Box(r,InkBlue,.9f,11);
        TextAt(r,message,13,Gold,true);
    }
}
