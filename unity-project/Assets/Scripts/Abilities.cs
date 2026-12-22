using UnityEngine;

public partial class KnotGame
{
    readonly SpriteRenderer[] aura=new SpriteRenderer[2];
    SpriteRenderer echo;
    void Portal(int i,Vector2 direction,bool chain)
    {
        var rb=bodies[i];
        var start=rb.position;
        if(s.phase>0) {
            rb.position=new Vector2(Mathf.Clamp(start.x+direction.x*3,exit-5,exit+5),start.y);
            s.portal=rb.position; s.attached=false; s.echo=.65f;
            return;
        }
        Vector2 goal=start;
        float best=chain?0:tuning.radius+1;
        bool moving=false;
        void Consider(Vector2 target,bool onRail)
        {
            Vector2 delta=target-start;
            if(delta.magnitude<.6f || delta.magnitude>tuning.radius ||
                Vector2.Dot(direction,delta.normalized)<.4f ||
                (!solo && Vector2.Distance(target,bodies[1-i].position)>tuning.radius)) return;
            if(chain?delta.magnitude<=best:delta.magnitude>=best) return;
            goal=target; moving=onRail; best=delta.magnitude;
        }
        if(s.bonus<=0) {
            if(rail && direction.y>.5f) Consider(RailPosition+Vector2.up*.7f,true);
            if(!moving) {
                for(int m=0;m<anchors.Count-(Full || solo?0:1);m++) if(surfaces[m].solid.enabled) Consider(anchors[m],false);
            }
        } else foreach(var point in anchors) Consider(point,false);
        if(goal==start) return;
        rb.position=goal;
        s.portal=goal; s.attached=moving; s.echo=chain?3:.65f;
        if(chain && !solo) {
            Vector2 other=bodies[1-i].position;
            if(Vector2.Distance(other,start)<2.5f) bodies[1-i].position=start;
        }
    }
    void Activate(int i,int slot,InputFrame input,ref Vector2 v)
    {
        int hero=Hero(i);
        var direction=input.aim.sqrMagnitude>.1f ? input.aim.normalized : new Vector2(facing[i],0);
        var other=solo?null:bodies[1-i];
        var rb=bodies[i];
        s.flash[i]=.36f;
        Tone(.8f+.22f*slot+.08f*hero);
        switch(hero*4+slot) {
            case 0: // Portal corto
                if(s.phase>0) Portal(i,direction,false);
                else Shoot(i,s.sight);
                break;
            case 1: // Snap
                dash[i]=.23f; v=direction*Mathf.Max(13,v.magnitude);
                if(!flight && s.time-lastSnap<2) { s.integrity-=4; Injure(i); }
                lastSnap=s.time;
                break;
            case 2: // Espejo
                s.reflect=1.4f; s.flash[i]=1.4f;
                break;
            case 3: // Doble umbral
                Portal(i,direction,true); s.reflect=2;
                break;
            case 4: // Rueda
                dash[i]=.38f; v.x=facing[i]*12; s.flash[i]=.4f;
                break;
            case 5: // Slam
                v.y=-14; s.freeze=2; s.slam=true;
                break;
            case 6: // Pulso
                s.freeze=3; s.clearMist=3; s.reflect=1; s.flash[i]=1;
                break;
            case 7: // Ancla
                if(solo) { v=Vector2.up*12; break; }
                other.linearVelocity=Vector2.ClampMagnitude(rb.position-other.position,1)*12+Vector2.up*6;
                v=Vector2.zero; s.reflect=.7f;
                break;
            case 8: // Panza-Jet
                dash[i]=.52f; v.x=facing[i]*11; v.y=Mathf.Min(v.y,0); s.flash[i]=.55f;
                break;
            case 9: // Estela
                s.freeze=2; s.clearMist=4; s.flash[i]=1; v.x*=1.35f;
                break;
            case 10: // Rebote
                v=new Vector2(-facing[i]*9,tuning.jump); dash[i]=.28f; s.reflect=.8f;
                break;
            case 11: // Buceo
                v.y=-16; if(!solo) other.linearVelocity=new Vector2(other.linearVelocity.x,-10);
                s.clearMist=4; s.flash[i]=.7f;
                break;
        }
        BossHit(hero,slot);
    }
    void Effects(float dt)
    {
        s.reflect=Mathf.Max(0,s.reflect-dt);
        s.clearMist=Mathf.Max(0,s.clearMist-dt);
        if(s.phase!=3 && s.phase!=4) s.echo=Mathf.Max(0,s.echo-dt);
        for(int i=0;i<party;i++) s.flash[i]=Mathf.Max(0,s.flash[i]-dt);
    }
    void RenderEffects()
    {
        for(int i=0;i<party;i++) {
            aura[i].transform.position=bodies[i].position;
            aura[i].enabled=s.flash[i]>0;
        }
        echo.enabled=s.echo>0;
        echo.transform.position=s.attached?RailPosition+Vector2.up*.7f:s.portal;
        if(mist) mist.enabled=s.clearMist<=0;
    }
}
