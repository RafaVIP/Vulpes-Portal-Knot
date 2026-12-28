using UnityEngine;

public partial class KnotGame
{
    bool AtRelay()
    {
        if(plan==null || solo) return false;
        foreach(var g in plan.gates) {
            var p=plan.Local(g.x,g.y+.5f);
            if(Vector2.Distance(p,s.position[0])<4 && Vector2.Distance(p,s.position[1])<4) return true;
        }
        return false;
    }

    // The bit belongs to the level state so both peers, the sprint return and checkpoints agree.
    bool Broken(int j) => (s.openWalls & (1<<j))!=0;
    void ChapterGates(int i,ref Vector2 v)
    {
        if(plan==null || flight) return;
        var body=bodies[i];
        Vector2 pos=body.position;
        float dt=Time.fixedDeltaTime;
        if(s.levelId==5) {
            if((s.nodes&1)==0 && pos.y>30-plan.oy && pos.x>48.25f-plan.ox) {
                pos.x=48.25f-plan.ox; v.x=Mathf.Min(0,v.x);
            }
            if(!Full && pos.y<22-plan.oy && pos.x>110.25f-plan.ox) {
                pos.x=110.25f-plan.ox; v.x=Mathf.Min(0,v.x);
            }
            body.position=s.position[i]=pos;
        }
        for(int j=0;j<plan.gates.Length;j++){
            var g=plan.gates[j];
            if(g.kind=="F" || Broken(j)) continue;
            Vector2 d=pos-plan.Local(g.x,g.y);
            if(d.y<-.15f || d.y>g.h+.35f) continue;
            var swing=s.arts[1];
            if(g.kind=="G" && Hero(i)==1 && swing.owner==i && swing.left>0 &&
               Mathf.Abs(d.x)<HeroStats.For(1).reach+.75f && (swing.special || d.x*swing.dir.x<0)){
                s.openWalls|=1<<j;
                Tone(.49f);
                continue;
            }
            if(g.kind=="D" && d.y<.88f && Mathf.Abs(d.x)<1.72f && IceDashing(i) && d.x*v.x<=0){
                float sideOut=Mathf.Sign(v.x);
                pos=plan.Local(g.x+sideOut*1.62f,g.y+.53f);
                body.position=s.position[i]=pos;
                v.y=0;
                if(!solo && Vector2.Distance(s.position[1-i],pos)<5.6f){
                    bodies[1-i].position=s.position[1-i]=pos+Vector2.right*(sideOut*.37f);
                    bodies[1-i].linearVelocity=s.velocity[1-i]=Vector2.zero;
                }
                continue;
            }
            float radius=g.kind=="D"?1.49f:1.21f;
            float side=d.x<0?-1:1;
            if(Mathf.Abs(d.x)+side*v.x*dt<radius) {
                pos.x=g.x-plan.ox+side*radius;
                body.position=s.position[i]=pos;
                if(v.x*side<0) v.x=0;
            }
        }
        if(pos.x<.39f-plan.ox || pos.x>plan.w-.39f-plan.ox){
            pos.x=Mathf.Clamp(pos.x,.39f-plan.ox,plan.w-.39f-plan.ox);
            body.position=s.position[i]=pos; v.x=0;
        }
    }
    bool BlockedCrossing(Vector2 from,Vector2 to)
    {
        if(plan==null) return false;
        if(s.levelId==5 && ((s.nodes&1)==0 && to.y>30-plan.oy && to.x>48.25f-plan.ox ||
            !Full && to.y<22-plan.oy && to.x>110.25f-plan.ox)) return true;
        for(int j=0;j<plan.gates.Length;j++){
            var g=plan.gates[j];
            if(g.kind=="F" || Broken(j)) continue;
            var p=plan.Local(g.x,g.y);
            if((from.x-p.x)*(to.x-p.x)>=0) continue;
            float y=Mathf.Lerp(from.y,to.y,Mathf.InverseLerp(from.x,to.x,p.x));
            if(y>=p.y-.1f && y<p.y+g.h) return true;
        }
        return false;
    }
}
