using UnityEngine;

public partial class KnotGame
{
    bool Cathedral => s.arena && s.levelId==10;
    const int Toll=0, Sulfur=1, Swoop=2, Convergence=3;

    readonly SpriteRenderer[] cathedralLights=new SpriteRenderer[3];
    Sprite fissure;
    int lastInvocation;
    const float StepHeight=1.52f, Outer=6.6f, Inner=3.3f;
    const float BossFoot=.95f;
    // Mirrored staircases share the centre. Each outer pair is a vertical portal lane.
    static readonly Vector2[] altarSteps={
        new(-Outer,StepHeight), new(-Inner,2*StepHeight), new(-Outer,3*StepHeight),
        new(0,StepHeight), new(Inner,2*StepHeight), new(Outer,StepHeight),
        new(Outer,3*StepHeight)
    };
    static readonly int[] chaseOrder={1,2,3,4,6,5,3,0};
    public static Vector2 AltarLanding(int index) =>
        altarSteps[chaseOrder[index%chaseOrder.Length]]+Vector2.up*BossFoot;
    public static int PerchLimit(int players) => players==1?5:8;
    public static bool PandaLaunch(Vector2 p) =>
        Mathf.Abs(Mathf.Abs(p.x)-Outer)<1.35f && Mathf.Abs(p.y-StepHeight-.51f)<.28f;
    public static float DashLift(float vertical) => vertical>.45f?9.6f:vertical<-.45f?-8:0;

    void LeavePerch(Foe f)
    {
        f.start=f.pos;
        f.target=AltarLanding(f.perchIndex++);
        if(f.collapseAt>0) {
            var prey=s.position[f.invocation%party];
            float best=float.MaxValue;
            foreach(var step in altarSteps) {
                Vector2 dest=step+Vector2.up*BossFoot;
                if((dest-f.pos).sqrMagnitude<2) continue;
                float distance=(dest-prey).sqrMagnitude;
                if(distance<best) { best=distance; f.target=dest; }
            }
        }
        f.emberA=s.position[0];
        f.emberB=party==2?s.position[1]:f.emberA;
        f.perchDamage=f.hitMask=0;
        Enter(f,Airborne,Crossing);
    }

    // A single snapshot per player. Bolts pass through the original position, never home.
    public static Vector2 ChaseBolt(Foe f,int index,float u)
    {
        var source=f.start+Vector2.up*2.1f;
        var aim=index==0?f.emberA:f.emberB;
        return Vector2.LerpUnclamped(source,aim,u*1.32f);
    }

    void ChaseHazards(Foe f)
    {
        float u=1-f.timer/Crossing;
        for(int i=0;i<party;i++) {
            if((f.hitMask&(1<<i))!=0 || IceDashing(i) || flight) continue;
            for(int j=0;j<party;j++) {
                var bolt=ChaseBolt(f,j,u);
                var before=ChaseBolt(f,j,Mathf.Max(0,u-Time.fixedDeltaTime*2/Crossing));
                if(SegmentDistance(s.position[i],before,bolt)>.51f) continue;
                f.hitMask|=1<<i;
                if(s.reflect<=0) Damage(i,Mathf.Sign(bolt.x-f.start.x));
                break;
            }
        }
    }

    void LoadFissure()
    {
        if(!fissure) {
            fissure=Effect(128,384,(x,y)=>{
                float h=y/384f;
                float d=Mathf.Abs(x-64+12*Mathf.Sin(y*.06f)+6*Mathf.Cos(y*.14f));
                float heat=Mathf.Clamp01(1-d/(3+48*h));
                Color c=Color.Lerp(Ink("E60C4C"),Ink("FFF4FC"),heat*heat);
                c.a=heat*Mathf.Clamp01(h*8);
                return c;
            });
        }
    }
    void PlaceCathedral()
    {
        lastInvocation=0;
        InitChapel();
        if(!cathedralSky) cathedralSky=Illustration("Catedral");
        LoadFissure();
        exit=8.8f;
        finishHeight=0;
        Rock(0,0,BridgeWidth);
        surfaces[0].tile.enabled=false;
        if(!masonry) Stonework();
        deckRoot=new GameObject("Suelo fracturable").transform;
        deckRoot.SetParent(world.transform,false);
        for(int j=-5;j<=5;j++) {
            var stone=Shape("Sello de basalto",new Vector2(j*2,-.47f),.94f,.94f,"D18C68",-1);
            stone.transform.SetParent(deckRoot,true);
            stone.sprite=ledges[9];
            stone.transform.localScale=new Vector3(2.02f/stone.sprite.bounds.size.x,.94f,1);
            var inlay=Shape("Incrustación",new Vector2(j*2,-.57f),.26f,.26f,"FFBB56",0);
            inlay.sprite=prism;
            inlay.transform.SetParent(deckRoot,true);
        }
        var rim=Shape("Friso del altar",new Vector2(0,-.33f),1,1,"DB8856",-2);
        rim.transform.SetParent(deckRoot,true);
        rim.sprite=masonry;
        rim.transform.localScale=new Vector3(22/masonry.bounds.size.x,.67f,1);
        for(int side=-1;side<=1;side+=2) {
            var pad=Shape("Resorte de jade",new Vector2(side*Outer,StepHeight+.09f),2.7f,.12f,"6EFFE2",2);
            pad.sprite=halo;
            for(int k=0;k<3;k++)
                Shape("Ascenso",new Vector2(side*Outer,StepHeight+.2f+k*.2f),.23f,.23f,"83FFE7",2).sprite=prism;
            var wall=Shape("Contrafuerte",new Vector2(side*10.54f,5),.4f,12,"FFFFFF");
            wall.enabled=false;
            wall.gameObject.AddComponent<BoxCollider2D>();
        }
        foreach(var step in altarSteps) Rock(step.x,step.y,2.85f);
        for(int i=0;i<3;i++) {
            var glow=cathedralLights[i]=Shape("Resonancia",new Vector2((i-1)*5.76f,6),4,4,"FF802A",-12);
            glow.sprite=halo;
        }
        gate=Shape("Sello de Monserrate",new Vector2(exit,1.5f),2.6f,3,"FFFFFF",-3);
        gate.sprite=arch;
        announcedVictory=false;
    }

    public static int MesiferLife(int players) => players==1?30:48;
    public static int Invocation(int sequence,bool broken) =>
        broken && sequence%2==0 ? Convergence : sequence%3;
    static float RitualLength(int attack) => attack switch {Toll=>1.75f,Sulfur=>.85f,Swoop=>.68f,_=>1.52f};
    static float RitualAge(Foe f) => Mathf.Clamp01(1-f.timer/RitualLength(f.attack));
    static float Vent(Foe f,int j) => f.target.x+(j-1)*3.7f;
    static string MesiferHint(Foe f) {
        if(f.Warded) return f.wave==1?"Oleada 1 / 2   ·   Derrota a los invocados":"Oleada 2 / 2   ·   Rompe el aura";
        if(f.cycle==Airborne) return "Esquiva el fuego y sigue el sello dorado";
        if(f.cycle==Descending) return "Descenso   ·   Busca dónde aterriza";
        if(f.cycle==Recover) return "El sello lo retiene   ·   ¡Ataca!";
        if(f.cycle==Patrol) return "Portales ↑   ·   Dash ↑   ·   Salto en jade";
        return f.attack switch {
            Toll=>"Estruendo   ·   Salta la onda",
            Sulfur=>"Azufre   ·   Sal de las grietas",
            Swoop=>"Guadaña   ·   Salta para evitar 2 corazones",
            _=>"Campanas   ·   Salta al cerrarse el cerco"
        };
    }
    static float WaveHeight(Foe f) => Mathf.Max(.48f,f.start.y-.47f);
    static float WaveX(Foe f,int side,float u) => f.attack==Toll?
        f.start.x+side*18*u:side*(10.5f-13*u);

    public static int RitualDamage(Foe f) => f.attack==Swoop?2:1;
    public static bool RitualHit(Foe f,Vector2 pos,float u)
    {
        if(f.attack==Sulfur) {
            for(int j=0;j<3;j++)
                if(Mathf.Abs(pos.x-Vent(f,j))<.69f && pos.y<6.3f && u>.07f && u<.86f) return true;
            return false;
        }
        if(f.attack==Swoop) {
            Vector2 d=pos-new Vector2(f.pos.x,f.pos.y+.16f);
            return d.x*d.x/(2.28f*2.28f)+d.y*d.y/(1.17f*1.17f)<1;
        }
        if(Mathf.Abs(pos.y-WaveHeight(f))>.77f) return false;
        return Mathf.Min(Mathf.Abs(pos.x-WaveX(f,-1,u)),Mathf.Abs(pos.x-WaveX(f,1,u)))<.65f;
    }

    void FightMesifer(Foe f,float dt)
    {
        if(f.Warded) { PatrolSky(f,dt); return; }
        bool broken=f.hp<=MesiferLife(party)/2;
        f.timer-=AttackClock(f,dt)*(broken?1.51f:1.17f);
        if(f.cycle==Airborne || f.cycle==Descending) {
            f.pos=f.cycle==Descending?Vector2.Lerp(f.start,f.target,Mathf.SmoothStep(0,1,1-f.timer/Crossing)):FlightPath(f.start,f.target,1-f.timer/Crossing);
            if(f.cycle==Airborne) ChaseHazards(f);
            if(f.timer>0) return;
            f.pos=f.target;
            if(f.wave==3 && f.cycle==Descending) {

                f.perchDamage=0;
                Enter(f,Recover,1.4f);
                return;
            }
        }
        if(f.cycle==Airborne) {
            Enter(f,Patrol,broken?.38f:.6f);
            return;
        }
        if(f.cycle==Recover && f.timer<=0) {
            LeavePerch(f);
            return;
        }
        if(f.cycle==Strike) {
            float u=RitualAge(f);
            if(f.attack==Swoop) f.pos=Vector2.Lerp(f.start,f.target,u);
            for(int i=0;i<party;i++) {
                if(IceDashing(i) || (f.hitMask&(1<<i))!=0 || !RitualHit(f,s.position[i],u)) continue;
                f.hitMask|=1<<i;
                if(s.reflect>0 && f.attack!=Sulfur) Wound(f,2,Hero(i));
                else Damage(i,Mathf.Sign(s.position[i].x-f.pos.x),RitualDamage(f));
                if(f.cycle!=Strike || f.hp<=0) return;
            }
            if(f.timer<=0) Enter(f,Recover,broken?.85f:1.25f);
            return;
        }
        if(f.timer>0) return;
        if(f.cycle==Warning) {
            f.hitMask=0;
            Enter(f,Strike,RitualLength(f.attack));
            return;
        }
        f.start=f.pos;
        var target=s.position[f.invocation%party];
        f.attack=Invocation(f.invocation++,broken);
        f.target=new Vector2(Mathf.Clamp(target.x,-9,9),.95f);
        if(f.attack==Swoop)
            f.target=AltarLanding(f.perchIndex++);
        Enter(f,Warning,broken?1.03f:1.42f);
    }

    void DrawMesifer(Threat t,Foe f)
    {
        float time=s.weatherTime;
        bool alive=f.hp>0, warning=alive && f.cycle==Warning, strike=alive && f.cycle==Strike;
        float u=RitualAge(f), pulse=.5f+.5f*Mathf.Sin(time*15);
        if(f.invocation!=lastInvocation) { lastInvocation=f.invocation; Tone(f.attack==Toll?.46f:.67f); }
        float fade=alive?1:Mathf.Clamp01(1-(time-f.impactAt)/1.6f);
        var tint=f.hp<=MesiferLife(party)/2?Ink("FF989B"):Color.white;
        if(f.impactAt>0 && time-f.impactAt<.16f) tint=Ink("FF5442");
        tint.a=fade; t.body.color=tint;
        PoseBoss(f,tint,warning,strike,u);
        AnimateChapel(f,warning,strike,u);
        for(int i=0;i<3;i++) {
            var glow=cathedralLights[i];
            glow.color=alive?Ink(warning?"FF4B24":"FFC452"):Ink("70FFE4");
            if(i!=1) glow.transform.position=new Vector2((i-1)*5.85f,7.35f);
            glow.transform.localScale=Vector3.one*((i==1?5:2)+(warning?pulse*3:.45f*Mathf.Sin(time*2+i)));
        }
        foreach(var part in t.trail) { part.enabled=false; part.sharedMaterial=normalSky; }
        if(alive && f.cycle==Airborne && !f.Warded) {
            var seal=t.trail[2];
            seal.enabled=true;
            seal.sprite=dial;
            seal.color=Ink("FFE583");
            seal.transform.position=f.target-Vector2.up*.82f;
            seal.transform.rotation=Quaternion.identity;
            seal.transform.localScale=new Vector3(2.6f,.42f+.2f*pulse,1);
            for(int j=0;j<party;j++) {
                var orb=t.trail[j];
                orb.enabled=true;
                var point=ChaseBolt(f,j,1-f.timer/Crossing);
                Fly(orb,fireball[EnergyFrame],point,ChaseBolt(f,j,1)-ChaseBolt(f,j,0),1);
            }
            return;
        }
        if(!warning && !strike) return;
        if(f.attack==Sulfur) {
            for(int j=0;j<3;j++) {
                var vent=t.trail[j];
                vent.enabled=true;
                vent.sprite=warning?dial:fissure;
                vent.color=warning?new Color(1,.25f+.55f*pulse,.08f):Color.white;
                float h=warning?.47f:6.8f*Mathf.Clamp01(Mathf.Min(u*12,(1-u)*6));
                vent.transform.position=new Vector2(Vent(f,j),h*.5f);
                vent.transform.rotation=Quaternion.identity;
                vent.transform.localScale=new Vector3(2.1f,h,1);
                if(strike) {
                    var core=t.trail[j+3];
                    core.enabled=true; core.sprite=halo; core.color=Ink("FF5997");
                    core.transform.position=new Vector2(Vent(f,j),.35f);
                    core.transform.localScale=Vector3.one*(2+pulse);
                }
            }
        } else if(f.attack==Swoop) {
            if(strike) for(int j=0;j<7;j++) {
                var ember=t.trail[j]; ember.enabled=true; ember.sprite=halo; ember.color=Ink("FF4682");
                ember.transform.position=Vector2.Lerp(f.start,f.target,u-j*.047f);
                ember.transform.localScale=Vector3.one*(2.6f-.29f*j);
            }
        } else {
            for(int side=-1;side<=1;side+=2) {
                var wave=t.trail[side+1]; wave.enabled=true;
                var point=new Vector2(WaveX(f,side,strike?u:0),WaveHeight(f));

                wave.sprite=square; wave.sharedMaterial=roseFire;
                wave.transform.position=point;
                wave.transform.localScale=Vector3.one*1.64f;
                wave.color=Color.white;
                if(warning) wave.color=new Color(1,.72f,.83f,.4f+.6f*pulse);
            }
        }
    }
}
