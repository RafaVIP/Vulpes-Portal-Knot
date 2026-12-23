using UnityEngine;
using static LastPursuit;

public partial class KnotGame
{
    bool ChaseVisible=>s.chase.stage>=Running || s.chase.stage==Intro && s.elapsed>=PunchDuration;
    void ChaseStep(float dt) {
        var c=s.chase;
        if(c.stage==Intro) {
            s.elapsed+=dt;
            c.age=PassageTime;
            if(c.age>=1.5f && c.age-dt<1.5f) Tone(.35f);
            if(c.age>=2.65f && c.age-dt<2.65f) Tone(1.8f);
            if(c.age<4.9f) return;
        } else if(c.stage==Burned) {
            c.age+=dt;
            if(c.age<1.2f) return;
        } else if(c.stage==Taken) {
            c.age+=dt;
            if(c.age>=1.02f && c.age-dt<1.02f) Tone(1.69f);
            if(c.age>=1.22f && c.age-dt<1.22f) Tone(2.01f);
            if(c.age>=3.65f) { s.elapsed=6; AdvanceTransition(0); }
            return;
        } else {
            c.players=party;c.Advance(dt);
            bool finished=true;
            float leader=0;
            for(int i=0;i<party;i++) {
                TryRead(i+1,s.tick,out var f);
                var p=c.team[i];
                int before=p.hero,wall=c.broken;
                if(!solo && p.x>c.fire+777 && p.warp<=0 && p.ground && p.dash<=0) f.move.x=Mathf.Min(0,f.move.x);
                if(!c.Step(i,f,dt)) {
                    c.stage=Burned;c.age=0;s.transition=-1;Tone(.32f);return;
                }
                if(p.dash>0 && (f.pressed&2)!=0) Tone(1.34f);
                if(before!=p.hero || p.warp==.29f || p.warp==.32f) Tone(1.64f);
                if(wall!=c.broken) Tone(.62f);
                leader=Mathf.Max(leader,p.x);
                finished&=p.done;
            }
            // Keep the trailing player on screen while the leader crosses a rift.
            float tail=solo?leader:Mathf.Min(c.team[0].x,c.team[1].x);
            c.fire=Mathf.Max(c.fire,Mathf.Min(leader-457,tail-180));
            if(finished) { c.stage=Taken;c.age=0;BeginTransition(1); }
            return;
        }
        c.StartRun(Hero(0),Hero(1));
        s.transition=0;s.elapsed=0;Tone(1.2f);
        safe=new SavePoint(s);
    }
}
