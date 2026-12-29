using UnityEngine;

public partial class KnotGame
{
    public static bool TouchesNode(Vector2 position,Vector2 node) =>
        (position-node).sqrMagnitude<1.2f*1.2f;

    // Select one valid input before spending any cooldown. Persistent buffs outlive their casts.
    public static int NextSkill(GameState state,int player,int hero,int pressed,bool wingsBlocked,bool dashing,int slots)
    {
        if((pressed&15)==0 || dashing || state.arts[hero].left>0) return -1;
        if(hero==0 && (state.linkPoseLeft>0 || state.mirror>0)) return -1;
        if(hero==1 && state.WindingUp) return -1;
        if(hero==2 && state.wingLeft>0) return -1;
        for(int j=0;j<slots;j++) {
            if((pressed&(1<<j))==0) continue;
            if(hero==2 && j==2 && wingsBlocked || hero==1 && j==3 && (state.rageLeft>0 || state.rageDelay>0) ||
               hero==1 && j==1 && (state.tonicCharges==0 || state.tonicLeft>0)) continue;
            if((hero==0 && j==1?state.portalDelay:state.cooldown[player*4+j])<=0) return j;
        }
        return -1;
    }

    readonly bool[] falling=new bool[2];
    readonly Vector2[] previousFeet=new Vector2[2];
    readonly float[] peak=new float[2];
    public static int FallCost(float metres,int hero) =>
        Mathf.Max(0,Mathf.FloorToInt((metres+.001f)/10)-1)*(hero==1?2:1);
    void TrackFall(int i,Vector2 pos,bool landed,float vy)
    {
        // Split the trajectory at warps, gliding, travel and moving supports.
        if(flight || s.Gliding(i) || (previousFeet[i]-pos).sqrMagnitude>4) falling[i]=false;
        previousFeet[i]=pos;
        if(flight || s.Gliding(i)) return;
        if(!falling[i]) peak[i]=pos.y;
        peak[i]=Mathf.Max(peak[i],pos.y);
        if(landed && vy<=.2f) {
            int damage=FallCost(peak[i]-pos.y+.02f,Hero(i));
            if(falling[i] && damage>0 && s.TakeHit(Hero(i),damage)) {
                s.victim=i; s.injury=.42f; hurt[i]=s.time+.75f; Tone(.53f);
            }
            falling[i]=false;
        } else falling[i]=true;
    }

    void Simulate()
    {
        float dt=Time.fixedDeltaTime;
        if(s.chase.stage!=0) { ChaseStep(dt); return; }
        if(s.transition!=0) { AdvanceTransition(dt); return; }
        s.injury=Mathf.Max(0,s.injury-dt);
        s.fadeIn=Mathf.Max(0,s.fadeIn-dt);
        s.rayLife=Mathf.Max(0,s.rayLife-dt);
        if(solo) SpiritTick(dt);
        s.time+=dt; Effects(dt);
        s.portalDelay=Rules.TickPortal(s.portalDelay,dt);
        s.portalProtection=Rules.TickPortal(s.portalProtection,dt);
        if(plan!=null && s.levelId==5 && !s.arena) BoardFrostLift();
        if(!Blizzard) { s.weatherTime+=dt; MoveSurfaces(); }
        if(FreeExplore) Travel();
        AdvanceLinkPose(dt);
        for(int k=0;k<8;k++) s.cooldown[k]=s.cooldown[k]<=dt+.00001f?0:s.cooldown[k]-dt;
        int crouching=0;
        for(int i=0;i<party;i++) {
            var rb=bodies[i];
            var stats=HeroStats.For(Hero(i));
            Vector2 pos=s.position[i]=rb.position;
            TryRead(i+1,s.tick,out var f);
            if(Hero(i)==0) {
                if(f.aim.sqrMagnitude>.04f) s.sight=f.aim.normalized;
                else if(s.sight.sqrMagnitude<.1f) s.sight=Vector2.right*facing[i];
                if((f.pressed&64)!=0) f.pressed|=2;
            }
            if(f.move.y<-.5f) crouching++;
            var v=rb.linearVelocity;
            var ground=Physics2D.Raycast(pos,Vector2.down,.59f,1<<Ground);
            bool grounded=ground;
            TrackFall(i,pos,grounded,v.y);
            if(!grounded && Mathf.Abs(v.y)<.05f && rb.IsTouchingLayers(1<<Ground)) {
                // A capsule resting on a corner with no support under its centre slides off.
                var edge=Physics2D.Raycast(pos+Vector2.left*.23f,Vector2.down,.64f,1<<Ground);
                float outward=edge?1:-1;
                if(f.move.x*outward>=0) f.move.x=outward*Mathf.Max(.22f,Mathf.Abs(f.move.x));
            }
            if(s.wingOwner==i && (Hero(i)!=2 || flight || grounded && v.y<=0)) s.wingLeft=0;
            grace[i]=grounded?tuning.grace:grace[i]-dt;
            jump[i]=(f.pressed&16)!=0?tuning.buffer:jump[i]-dt;
            if(Mathf.Abs(f.move.x)>.1f) facing[i]=Mathf.Sign(f.move.x);
            if((dash[i]-=dt)<=.00001f || Hero(i)!=2 && iceBurst[i]!=0) {
                bool endedBurst=iceBurst[i]!=0;
                if(endedBurst) coast[i]=Mathf.Sign(iceBurst[i])*HeroStats.CoastSeconds;
                if(Hero(i)!=2 || flight) coast[i]=0;
                iceBurst[i]=0;
                float desired=f.move.x*tuning.speed*s.SpeedFactor(Hero(i));
                bool coasting=coast[i]!=0;
                desired+=HeroStats.Coast(ref coast[i],f.move.x,dt);
                v.x=s.levelId==5 && grounded && !coasting?Mathf.MoveTowards(v.x,desired,(Mathf.Abs(desired)<.1f?4:16)*dt):desired;
            }
            if(s.levelId==5 && plan!=null && grounded && !IceDashing(i) &&
               Mathf.Abs(pos.y+plan.oy-36.52f)<.26f && Mathf.Abs(pos.x+plan.ox-106)<3.6f)
                v.x=f.move.x*tuning.speed*s.SpeedFactor(Hero(i));
            Terrain(i,ref v,pos,ground,f,dt);
            if(grace[i]>0 && jump[i]>0 && v.y<=.2f) {
                Tone(1.2f); v.y=(Cathedral && Hero(i)==1 && PandaLaunch(pos)?13.6f:tuning.jump*stats.jumpFactor)*s.JumpBonus(Hero(i)); grace[i]=jump[i]=0;
                s.lastLeap=new Vector2(v.x,v.y);

            }
            if(!solo && (f.pressed&32)!=0 && (s.phase==3 || s.phase==5 || (!s.arena && s.phase==0 && (Together(0) || AtRelay()) && s.bonus<=0))) {
                Rules.Vote(s,i);
                if(s.phase==3 && s.roster==1) s.phase=4;
                if(s.phase==5 && s.roster==0) s.phase=6;
            }
            int hero=Hero(i);
            int slot=NextSkill(s,i,hero,f.pressed,grounded || flight,IceDashing(i),Slots);
            if(slot>=0) {
                if(!(hero==0 && slot==1 || hero==1 && slot==3))
                    s.cooldown[i*4+slot]=HeroStats.SkillCooldown(hero,slot,tuning.cooldown[slot])/(slot==0?s.AttackRate:1);
                Activate(i,slot,f,ref v);
            }
            if(s.Gliding(i)) {
                var drift=Vector2.ClampMagnitude(f.move,1)*tuning.speed*stats.speedFactor;
                // Counter the gravity applied by the next physics step.
                v.y=drift.y-Physics2D.gravity.y*rb.gravityScale*dt;
                if(coast[i]==0) v.x=drift.x;
            }
            if(iceBurst[i]!=0) v.x=iceBurst[i];
            if(flight) v=f.move*9;
            ChapterGates(i,ref v);
            s.velocity[i]=rb.linearVelocity=v;
            if(s.bonus>0 || s.arena) continue;
            for(int m=0;m<Count(Rules.Mask(s.levelId));m++)
                if(TouchesNode(pos,targets[m]) && (s.levelId!=5 || m!=0 || s.descentStart>=0 || flight)) s.nodes|=1<<m;
        }
        Traverse();
        if(!Blizzard) { Encounter(dt); Spikes(true); }
        if(s.arena && s.levelId==3 && !Blizzard) BridgeActivity(true);
        CombatStep(dt);
        ArenaFloor(!Blizzard);
        if(plan!=null && !flight)
            for(int i=0;i<party;i++)
                if(plan.Lethal(s.position[i])) { BeginTransition(-1); return; }
        float abyss=plan!=null?-plan.oy:s.levelId==5?-21:-3;
        bool defeated=s.Hearts(Hero(0))<=0 || (!solo && s.Hearts(Hero(1))<=0);
        bool fail=defeated || (solo ? !flight && s.position[0].y<abyss :
            s.position[0].y<abyss || s.position[1].y<abyss);

        if(s.bonus>0) {
            s.bonus-=dt;
            if(fail) { BeginTransition(-1); return; }
            if(s.bonus<=0 || At(new Vector2(exit,finishHeight+.5f))) {
                if(s.bonus>0) { exterior.rewards|=1<<s.levelId; exterior.shield=true; }
                Build(exterior);
            }
            return;
        }
        if(fail) { BeginTransition(-1); return; }
        CollectShards();
        if(!s.arena && s.arches && s.levelId>=3 && s.phase==0)
        for(int j=0;j<Count(Rules.Mask(s.levelId));j++) {
            if((s.rests&(1<<j))!=0 || !At(targets[j])) continue;
            s.rests|=1<<j; System.Array.Clear(s.wounds,0,3); s.halfHealed=false;
            s.checkpoint=true; safe=new SavePoint(s);
            safe.snapshot.foes=null;
            safe.snapshot.position=new[]{targets[j]+Vector2.left*.5f,targets[j]+Vector2.right*.5f};
        }
        if(!s.arena && (s.levelId==4 || s.levelId==7) && At(targets[0]) && crouching==party && (s.rewards&(1<<s.levelId))==0) {
            exterior=s.Copy(); var sprint=s.Copy();
            sprint.position=new[]{new Vector2(-1,1),new Vector2(1,1)};
            sprint.missiles.Clear();
            sprint.velocity=new Vector2[2]; sprint.bonus=s.levelId==4?35:45; sprint.floorId=new int[2]; Build(sprint); return;
        }
        if(!Full || Fracturing || flight || s.phase!=0 || !At(new Vector2(exit,finishHeight+.5f))) return;
        if(!s.arena && Rules.HasArena(s.levelId)) { BeginTransition(EnterArena); return; }
        if(Cathedral) { BeginTransition(3); s.chase.stage=LastPursuit.Intro; return; }
        BeginTransition(1);
    }

    void BossHit(int hero,int slot) => Rules.BossHit(s,solo,hero,slot);
}
