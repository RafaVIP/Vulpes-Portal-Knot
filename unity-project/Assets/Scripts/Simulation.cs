using UnityEngine;

public partial class KnotGame
{
    void Simulate()
    {
        float dt=Time.fixedDeltaTime;
        s.time+=dt;
        for(int k=0;k<8;k++) s.cooldown[k]=Mathf.Max(0,s.cooldown[k]-dt);
        int crouching=0;
        for(int i=0;i<2;i++) {
            var rb=bodies[i];
            Vector2 pos=s.position[i]=rb.position;
            TryRead(i+1,s.tick,out var f);
            if(f.move.y<-.5f) crouching++;
            var v=rb.linearVelocity;
            bool grounded=Physics2D.Raycast(pos,Vector2.down,.56f,1<<Ground);
            if(grounded && s.velocity[i].y<=-10) s.integrity-=8;
            grace[i]=grounded?tuning.grace:grace[i]-dt;
            jump[i]=(f.pressed&16)!=0?tuning.buffer:jump[i]-dt;
            if(Mathf.Abs(f.move.x)>.1f) facing[i]=Mathf.Sign(f.move.x);
            if((dash[i]-=dt)<=0) v.x=f.move.x*tuning.speed;
            if(grace[i]>0 && jump[i]>0) {
                v.y=tuning.jump; grace[i]=jump[i]=0;
                if(s.levelId==5 && pos.x< -3) v.y*=1.35f;
            }
            if((f.pressed&32)!=0 && (s.phase==3 || s.phase==5 || (s.phase==0 && Together(0) && s.bonus<=0))) {
                Rules.Vote(s,i);
                if(s.phase==3 && s.roster==1) s.phase=4;
                if(s.phase==5 && s.roster==0) s.phase=6;
            }
            for(int j=0;j<Rules.Slots(s.levelId);j++) {
                int k=i*4+j;
                if((f.pressed&(1<<j))==0 || s.cooldown[k]>0) continue;
                s.cooldown[k]=tuning.cooldown[j];
                int hero=Rules.Hero(s.roster,i);
                if(hero==0 && j==0 && s.bonus<=0) {
                    float best=tuning.radius;
                    if(rail && f.move.y>.5f && Vector2.Distance(pos,RailPosition)<tuning.radius &&
                        Vector2.Distance(RailPosition,bodies[1-i].position)<tuning.radius) {
                        rb.position=RailPosition+Vector2.up*.7f;
                        v=new Vector2(2*Mathf.Cos(s.railTime),0);
                        best=0;
                    }
                    for(int m=0;m<Count(Rules.Mask(s.levelId));m++) {
                        var delta=targets[m]-pos;
                        if(delta.x*facing[i]>.4f && delta.magnitude<best &&
                            Vector2.Distance(targets[m],bodies[1-i].position)<=tuning.radius) {
                            rb.position=targets[m]; best=delta.magnitude;
                        }
                    }
                } else if(j==0 || (hero==0 && j==1)) {
                    dash[i]=.22f; v.x=facing[i]*13;
                    if(j==1) { if(s.time-lastSnap<2) s.integrity-=4; lastSnap=s.time; }
                } else if(j==1) v.y=hero==1?-14:8;
                else if(j==2) v.y=tuning.jump;
                else v=Vector2.ClampMagnitude(bodies[1-i].position-pos,1)*14;
                if(j==1 && hero!=0) s.freeze=2;
                BossHit(hero,j);
            }
            s.velocity[i]=rb.linearVelocity=v;
            if(s.bonus>0) continue;
            for(int m=0;m<Count(Rules.Mask(s.levelId));m++)
                if(Vector2.Distance(pos,targets[m])<1.2f && (s.nodes&(1<<m))==0) {
                    s.nodes|=1<<m; s.integrity=Mathf.Min(100,s.integrity+20);
                }
            if(s.levelId>=4 && Mathf.Abs(pos.x-exit+1.8f)<.5f && pos.y<2) s.integrity-=dt*tuning.abrasion;
        }
        Encounter(dt);
        float length=Vector2.Distance(s.position[0],s.position[1]);
        bool fail=length>tuning.radius || s.integrity<=0 || s.position[0].y< -3 || s.position[1].y< -3;
        if(s.bonus>0) {
            s.bonus-=dt;
            if(fail || s.bonus<=0 || Together(exit)) {
                if(!fail && s.bonus>0) { exterior.rewards|=1<<s.levelId; exterior.shield=true; }
                Build(exterior);
            }
            return;
        }
        if(fail) { Build(safe.snapshot.Copy()); return; }
        if(Together(0)) s.integrity=Mathf.Min(100,s.integrity+tuning.recovery*dt);
        if(s.arches && s.levelId>=3 && !s.checkpoint && Together(5) && s.phase==0) {
            s.checkpoint=true; safe=new SavePoint(s);
            safe.snapshot.position=new[]{targets[1]+Vector2.left*.5f,targets[1]+Vector2.right*.5f};
        }
        if((s.levelId==4 || s.levelId==7) && Together(-5) && crouching==2 && (s.rewards&(1<<s.levelId))==0) {
            exterior=s.Copy(); var sprint=s.Copy();
            sprint.position=new[]{new Vector2(-1,1),new Vector2(1,1)};
            sprint.velocity=new Vector2[2]; sprint.bonus=s.levelId==4?35:45; Build(sprint); return;
        }
        if(!Full || !Together(exit) || s.phase!=0) return;
        if(s.levelId==10) { s.phase=1; s.roster=0; hurt=s.time+3; return; }
        var next=new GameState{levelId=s.levelId+1,roster=s.roster,arches=s.arches,rewards=s.rewards,shield=s.shield};
        safe=new SavePoint(next); Build(next);
    }

    void BossHit(int hero,int slot)
    {
        switch(s.phase) {
            case 1:
                if(hero==0 && slot==0) s.hits|=1;
                if(hero==1 && slot==1) s.hits|=2;
                if(s.hits==3) { s.phase=2; s.hits=0; }
                break;
            case 2:
                if(hero==0 && slot==0) s.phase=3;
                break;
            case 4:
                if(slot==1) s.hits|=hero==2?1:2;
                if(s.hits==3) s.phase=5;
                break;
            case 6:
                if(hero==0 && slot==2 && Vector2.Distance(s.position[0],s.position[1])>=8) {
                    s.campaignComplete=true; safe=new SavePoint(s);
                }
                break;
        }
    }
}
