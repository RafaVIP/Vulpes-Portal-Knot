using UnityEngine;

public partial class KnotGame
{
    static string WeaveColor(int hero) => hero==0?"CF8BFF":hero==1?"69FFC0":"88EFFF";
    const float Cord=3.45f;
    bool anchored,anchorHeld;
    Vector2 spirit,pin;
    float swingCarry,swapLeft,poisonLeft,knotTime,threadCharge;
    int nextSpirit;
    SpriteRenderer bead,glimmer;
    SpriteRenderer[] strand;
    readonly SpriteRenderer[] soulDust=new SpriteRenderer[16];
    const int Knots=42;
    void MakeSpirit()
    {
        anchored=anchorHeld=false;
        swingCarry=swapLeft=poisonLeft=knotTime=threadCharge=0;
        if(!solo) return;
        spirit=s.position[0]+Vector2.up;
        strand=new SpriteRenderer[Knots];
        for(int i=0;i<Knots;i++)
            strand[i]=Shape("Hebra",default,1,.05f,"FFFFFF",7);
        for(int j=0;j<soulDust.Length;j++)
            soulDust[j]=Shape("Recuerdo",spirit,.11f,.11f,"FFFFFF",8);
        bead=Shape("Alma",spirit,.39f,.39f,"FFFFFF",9);
        glimmer=Shape("Vínculo",spirit,1.4f,1.4f,"FFFFFF",8);
        glimmer.sprite=halo;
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
        knotTime=Mathf.Max(0,knotTime-dt);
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
    void DrawSpirit()
    {
        if(!solo) return;
        int h=Hero(0);
        float t=s.weatherTime;
        Vector2 p=bodies[0].position+Vector2.up*.32f;
        bool danger=false;
        if(s.foes!=null) foreach(var foe in s.foes) if(foe.hp>0 && (foe.pos-p).sqrMagnitude<12) danger=true;
        float charge=anchored?threadCharge:0;
        float flash=swapLeft>0?Mathf.Sin(swapLeft/.38f*Mathf.PI):0;
        float wrap=Mathf.Max(flash,s.injury*2.3f);
        float weave=s.transition>0?Mathf.Clamp01(s.elapsed*2):Mathf.Max(knotTime,flash);
        float snap=s.transition<0?Mathf.Clamp01(s.elapsed*2):0;
        var follow=p+new Vector2(-facing[0]*(1.18f+.19f*Mathf.Cos(t*3)),.81f+.23f*Mathf.Sin(t*4));
        spirit=anchored?pin:Vector2.Lerp(spirit,follow,1-Mathf.Exp(-6*Time.deltaTime));
        Vector2 end=Vector2.Lerp(spirit,p,weave);
        var c=Ink(poisonLeft>0?"C7F13A":WeaveColor(h));
        c=Color.Lerp(c,Color.white,charge*.6f);
        c.a=1-snap;
        bead.sprite=h==0?prism:h==1?petal:flake;
        bead.transform.position=glimmer.transform.position=end;
        bead.transform.rotation=Quaternion.Euler(0,0,t*106);
        bead.color=glimmer.color=c;
        glimmer.transform.localScale=Vector3.one*(1.3f+charge*.85f+.19f*Mathf.Sin(t*6));
        Vector2 last=p;
        for(int i=0;i<Knots;i++) {
            float u=(i+1f)/Knots,arc=Mathf.Sin(u*Mathf.PI),a=u*6.283f;
            Vector2 q=Vector2.Lerp(p,end,u);
            q.y+=arc*(anchored?-.06f:-.29f+.08f*Mathf.Sin(t*6+u*5));
            if(danger) q.x+=arc*.046f*Mathf.Sin(34*t+13*u);
            q+=new Vector2(Mathf.Cos(a*2+t*10),Mathf.Sin(a*2+t*10))*arc*wrap;
            q=Vector2.Lerp(q,p+new Vector2(Mathf.Sin(2*a),Mathf.Cos(3*a))*.95f,weave);
            q+=new Vector2(Mathf.Sign(u-.5f),Mathf.Sin(16*a))*snap;
            var sr=strand[i];
            sr.enabled=Mathf.Abs(u-.5f)>=snap*.25f;
            ThreadSegment(sr,last,q,.045f+.032f*charge,c);
            last=q;
        }
        for(int i=0;i<soulDust.Length;i++) {
            float u=Mathf.Repeat(t*.88f+i*.381966f,1);
            float angle=i*2.4f+t*(flash>0?12:2);
            Vector2 dir=new Vector2(Mathf.Cos(angle),Mathf.Sin(angle));
            var part=soulDust[i];
            part.sprite=h==0?prism:h==1?petal:flake;
            part.transform.position=Vector2.Lerp(Vector2.Lerp(end,p,u)+dir*.17f,p+dir*(1.3f-u*.78f),flash);
            part.transform.rotation=Quaternion.Euler(0,0,angle*57.3f);
            part.transform.localScale=Vector3.one*(.085f+flash*.15f)*Mathf.Sin(u*Mathf.PI);
            part.color=Color.Lerp(c,Color.white,u*.57f);
            part.enabled=snap<.34f && s.transition==0;
        }
        if(flash>0) {
            var tint=skins[0].color;
            tint.a=1-flash*flash;
            skins[0].color=tint;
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
