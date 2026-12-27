using UnityEngine;

public partial class KnotGame
{
    bool initialAtlasFrame;
    void MechanismArt(float time)
    {
        for(int j=0;j<plan.parts.Length;j++) {
            var p=plan.parts[j];
            if(p.kind=="G"){
                int gateIndex=System.Array.FindIndex(plan.gates,g=>g.kind=="G" && g.x==p.x && Mathf.Abs(g.y+g.h/2-p.y)<.01f);
                var wall=liveArt[j];
                bool intact=gateIndex>=0 && !Broken(gateIndex);
                if(wall.enabled && !intact && gateIndex>=0 && !initialAtlasFrame)
                    Shatter(wall.transform.position,plan.gates[gateIndex].h,time);
                wall.enabled=intact;
            }
            if(p.kind=="mill") liveArt[j].transform.rotation=Quaternion.Euler(0,0,(p.x==62?-1:1)*time*32);
        }
        AnimateDetail(time);
        initialAtlasFrame=false;
        foreach(var f in surfaces) {
            if(!f.mark) continue;
            float d=f.kind==">"?1:-1;
            f.mark.transform.localPosition=new Vector2(d*(Mathf.Repeat(time*.59f,1)-.5f)*(f.width-.5f),.065f);
        }
    }

    // Four groups of gold chevrons painted over the ridges in the eclipse.
    static bool InUpdraft(Vector2 p)
    {
        float y=p.x<100?68:64;
        return p.y>=y-2 && p.y<y+11 &&
            (Mathf.Abs(p.x-42)<6 || Mathf.Abs(p.x-68)<6 ||
             Mathf.Abs(p.x-154)<6 || Mathf.Abs(p.x-179)<6);
    }

    void ChapterTerrain(int player,ref Vector2 velocity,RaycastHit2D ground,InputFrame frame)
    {
        if(DropToBalcony(player,frame,ground,ref velocity)) return;
        Vector2 at=bodies[player].position;
        // The centre shaft links the counterweights, loom and crown. Holding jump rides
        // the current. Release at a landing, or step sideways to leave the shaft.
        if(s.levelId==9 && Mathf.Abs(at.x)<1.82f && at.y>=-27 && at.y<(Full?40:26)
           && (frame.held&16)!=0 && frame.move.y>-.5f) {
            velocity.y=Mathf.MoveTowards(velocity.y,6.8f,48f*Time.fixedDeltaTime);
            jump[player]=grace[player]=0;
            return;
        }
        if(s.levelId==10 && InUpdraft(at+new Vector2(plan.ox,plan.oy)) && !ground)
            velocity.y+=tuning.gravity*.47f*Time.fixedDeltaTime;
        if(!ground || velocity.y>.2f) return;
        foreach(var f in surfaces) {
            if(f.solid!=ground.collider) continue;
            if(f.kind=="r" && velocity.x>0)
                velocity.y=-5*velocity.x/f.width;
            if(f.kind=="m" || f.kind=="lift") bodies[player].position+=f.delta;
            if(f.kind=="j" && s.levelId==7 && (frame.held&16)!=0){
                velocity.y=14f;
                jump[player]=grace[player]=0;
                Tone(1.4f);
            }
            if(f.kind=="j" && s.levelId==3 && s.freeze<=0){
                velocity.y=13.5f;
                Tone(.73f);
            }
            if(f.kind==">" || f.kind=="<") velocity.x+=f.kind==">"?2.8f:-2.8f;
            break;
        }
    }
}
