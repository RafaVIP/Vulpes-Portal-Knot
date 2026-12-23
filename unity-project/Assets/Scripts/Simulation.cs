using UnityEngine;

public partial class KnotGame
{
    bool NeedsChord => s.levelId==4 || s.levelId==6 || s.levelId==9;
    void Simulate()
    {
        float dt=Time.fixedDeltaTime;
        if(s.transition!=0) { AdvanceTransition(dt); return; }
        s.injury=Mathf.Max(0,s.injury-dt);
        s.fadeIn=Mathf.Max(0,s.fadeIn-dt);
        s.rayLife=Mathf.Max(0,s.rayLife-dt);
        if(solo) SpiritTick(dt);
        s.time+=dt; Effects(dt);
        s.portalDelay=Rules.TickPortal(s.portalDelay,dt);
        s.portalProtection=Rules.TickPortal(s.portalProtection,dt);
        if(!Blizzard) { s.weatherTime+=dt; MoveSurfaces(); }
        if(FreeExplore) Travel();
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
                if(solo && (anchored || swingCarry>0))
                    v.x=Mathf.MoveTowards(v.x,desired,dt*(anchored?15:4));
                else v.x=s.levelId==5 && grounded && !coasting?Mathf.MoveTowards(v.x,desired,(Mathf.Abs(desired)<.1f?4:16)*dt):desired;
            }
            Terrain(i,ref v,pos,ground,f,dt);
            if(grace[i]>0 && jump[i]>0 && v.y<=.2f) {
                Tone(1.2f); v.y=tuning.jump*stats.jumpFactor; grace[i]=jump[i]=0;

            }
            if(!solo && (f.pressed&32)!=0 && (s.phase==3 || s.phase==5 || (!s.arena && s.phase==0 && Together(0) && s.bonus<=0))) {
                Rules.Vote(s,i);
                if(s.phase==3 && s.roster==1) s.phase=4;
                if(s.phase==5 && s.roster==0) s.phase=6;
            }
            for(int j=0;j<Slots;j++) {
                int k=i*4+j;
                bool portal=Hero(i)==0 && j==1;
                if((f.pressed&(1<<j))==0 || (portal?s.portalDelay:s.cooldown[k])>0) continue;
                if(Hero(i)==2 && j==2 && (grounded || flight)) continue;
                bool panda=Hero(i)==1;
                if(panda && (s.WindingUp || s.bottlePending || j==3 && s.rageLeft>0)) continue;
                if((j==0 || j==3 || panda && (j==1 || j==2)) && s.arts[Hero(i)].left>0) continue;
                if(!portal) s.cooldown[k]=HeroStats.SkillCooldown(Hero(i),j,tuning.cooldown[j]);
                Activate(i,j,f,ref v);
            }
            if(s.Gliding(i)) {
                var drift=Vector2.ClampMagnitude(f.move,1)*tuning.speed*stats.speedFactor;
                // Counter the gravity applied by the next physics step.
                v.y=drift.y-Physics2D.gravity.y*rb.gravityScale*dt;
                if(coast[i]==0) v.x=drift.x;
            }
            if(iceBurst[i]!=0) v.x=iceBurst[i];
            if(solo) SwingThread(pos,f.move,ref v,dt);
            if(flight) v=f.move*9;
            s.velocity[i]=rb.linearVelocity=v;
            if(s.bonus>0 || s.arena) continue;
            for(int m=0;m<Count(Rules.Mask(s.levelId));m++)
                if((solo?ChordReady(pos):!NeedsChord || Vector2.Distance(pos,bodies[1-i].position)>=6) && Vector2.Distance(pos,targets[m])<1.2f && (s.nodes&(1<<m))==0) {
                    knotTime=1; s.nodes|=1<<m; s.integrity=Mathf.Min(100,s.integrity+20);
                }
        }
        if(s.bottlePending) {
            int owner=s.bottleOwner;
            if(owner>=party || Hero(owner)!=1) {
                s.bottlePending=false;
                s.bottleEnd=0;
            } else if(s.TickBottle(bodies[owner].position)) {
                Tone(s.bottleHit?1.94f:.62f);
                BossHit(1,1);
            }
        }
        Traverse();
        if(!Blizzard && !flight && mist && s.clearMist<=0 && s.portalProtection<=0)
            for(int i=0;i<party;i++) {
                var pos=s.position[i];
                if(Mathf.Abs(pos.x-exit+1.8f)<.5f && pos.y<finishHeight+2) {
                    if(solo) HitPlayer(i,1.15f);
                    else s.integrity-=dt*tuning.abrasion;
                }
            }
        if(!Blizzard) { Encounter(dt); Spikes(true); }
        if(s.arena && s.levelId==3 && !Blizzard) BridgeActivity(true);
        CombatStep(dt);
        float length=Vector2.Distance(s.position[0],s.position[1]);
        float abyss=s.levelId==5?-21:-3;
        bool defeated=s.Hearts(Hero(0))<=0 || (!solo && s.Hearts(Hero(1))<=0);
        bool fail=defeated || (solo ? !flight && s.position[0].y<abyss :
            Rules.OverLimit(length,tuning.radius,s.portalProtection) || s.integrity<=0 || s.position[0].y<abyss || s.position[1].y<abyss);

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
        if(!solo && Together(0) && s.time>Mathf.Max(hurt[0],hurt[1])+1) s.integrity=Mathf.Min(100,s.integrity+tuning.recovery*dt);
        CollectShards();
        if(!s.arena && s.arches && s.levelId>=3 && s.phase==0)
        for(int j=0;j<Count(Rules.Mask(s.levelId));j++) {
            if((s.rests&(1<<j))!=0 || !At(targets[j])) continue;
            s.rests|=1<<j; s.integrity=100; System.Array.Clear(s.wounds,0,3);
            s.checkpoint=true; safe=new SavePoint(s);
            safe.snapshot.foes=null;
            safe.snapshot.position=new[]{targets[j]+Vector2.left*.5f,targets[j]+Vector2.right*.5f};
        }
        if(!s.arena && (s.levelId==4 || s.levelId==7) && At(targets[0]) && crouching==party && (s.rewards&(1<<s.levelId))==0) {
            exterior=s.Copy(); var sprint=s.Copy();
            sprint.position=new[]{new Vector2(-1,1),new Vector2(1,1)};
            sprint.velocity=new Vector2[2]; sprint.bonus=s.levelId==4?35:45; sprint.floorId=new int[2]; Build(sprint); return;
        }
        if(!Full || flight || s.phase!=0 || !At(new Vector2(exit,finishHeight+.5f))) return;
        if(!s.arena && Rules.HasArena(s.levelId)) { BeginTransition(EnterArena); return; }
        if(FreeExplore) { BeginTransition(1); return; }
        BeginTransition(1);
    }

    void BossHit(int hero,int slot) => Rules.BossHit(s,solo,hero,slot);
}
