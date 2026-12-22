using UnityEngine;

public partial class KnotGame
{
    readonly SpriteRenderer[] mouths=new SpriteRenderer[2];
    SpriteRenderer pointer,reticle,shotLine;
    readonly bool[] inside=new bool[2];
    void MakeLinks()
    {
        for(int i=0;i<2;i++) {
            inside[i]=false;
            var r=mouths[i]=Shape("Enlace",default,2.25f,2.2f,i==0?"62FAFF":"FF9858",2);
            r.sprite=arch; Vortex(r);
        }
        pointer=Shape("Orbe guía",default,.43f,.43f,"67EFFF",9);
        pointer.sprite=ember;
        reticle=Shape("Punto de impacto",default,.55f,.55f,"FFFFFF",8);
        reticle.sprite=shock;
        shotLine=Shape("Descarga",default,1,1,"8BFAFF",8);
    }
    const int NoTarget=-1;
    int Trace(Vector2 origin,Vector2 dir,out Vector2 hit)
    {
        float best=tuning.radius;
        int index=NoTarget;
        var ray=new Ray(origin,dir);
        void Floor(int id,Vector2 centre,float width) {
            var bounds=new Bounds(centre-Vector2.up*.09f,new Vector3(width,.2f,1));
            if(bounds.IntersectRay(ray,out float distance) && distance<best) {
                index=id; best=distance;
            }
        }
        for(int j=0;j<surfaces.Count;j++) {
            var f=surfaces[j];
            if(f.solid.enabled) Floor(j,f.root.position,f.solid.size.x);
        }
        if(rail) Floor(surfaces.Count,RailPosition,2);
        for(int j=0;j<pack.Length;j++) {
            var f=s.foes[j];
            if(f.hp<=0) continue;
            var delta=f.pos-origin;
            float along=Vector2.Dot(dir,delta);
            float disc=.67f*.67f-(delta.sqrMagnitude-along*along);
            if(disc<0 || along<0) continue;
            float d=Mathf.Max(0,along-Mathf.Sqrt(disc));
            if(d<best) { best=d; index=-2-j; }
        }
        hit=origin+dir*best;
        return index;
    }
    Vector2 Base(int index)=>index==surfaces.Count?RailPosition:(Vector2)surfaces[index].root.position;
    bool OpenLink(int j) {
        int index=s.floorId[j]-1;
        return index>=0 && (index==surfaces.Count?rail!=null:index<surfaces.Count && surfaces[index].solid.enabled);
    }
    Vector2 Mouth(int j)=>Base(s.floorId[j]-1)+new Vector2(s.offset[j],1.02f);
    void Shoot(int i,Vector2 dir)
    {
        var start=bodies[i].position;
        int id=Trace(start,dir,out var point);
        s.rayFrom=start; s.rayTo=point; s.rayLife=.16f;
        s.portalDelay=Rules.PortalCooldown;
        s.flash[i]=.09f;
        if(id==NoTarget) return;
        if(id<0) {
            Wound(s.foes[-2-id],1);
            return;
        }
        int j=s.nextLink,other=1-j;
        float bound=id==surfaces.Count?.55f:Mathf.Max(0,surfaces[id].width*.48f-.41f);
        float offset=Mathf.Clamp(point.x-Base(id).x,-bound,bound);
        var goal=Base(id)+new Vector2(offset,1.02f);
        if(OpenLink(other) && Vector2.Distance(goal,Mouth(other))<1.1f) return;
        s.floorId[j]=id+1; s.offset[j]=offset;
        s.nextLink=other;
        Tone(j==0?1.4f:1.8f);
    }
    void Traverse()
    {
        if(!OpenLink(0) || !OpenLink(1)) return;
        for(int i=0;i<party;i++) {
            Vector2 p=bodies[i].position;
            int j=Vector2.Distance(p,Mouth(0))<.89f?0:Vector2.Distance(p,Mouth(1))<.89f?1:-1;
            if(j<0) { inside[i]=false; continue; }
            if(inside[i] || flight) continue;
            var dest=Mouth(1-j)-Vector2.up*.44f;
            if(!solo && Rules.OverLimit(Vector2.Distance(dest,bodies[1-i].position),tuning.radius,s.portalDelay)) continue;
            inside[i]=true;
            bodies[i].position=s.position[i]=dest;
            var velocity=bodies[i].linearVelocity;
            velocity.y=Mathf.Max(0,velocity.y);
            bodies[i].linearVelocity=s.velocity[i]=velocity;
            s.flash[i]=.29f;
            Tone(1.65f);
        }
    }
    void DrawLinks()
    {
        for(int j=0;j<2;j++) {
            mouths[j].enabled=OpenLink(j);
            if(mouths[j].enabled) mouths[j].transform.position=Mouth(j);
        }
        int fox=Hero(0)==0?0:party==2 && Hero(1)==0?1:-1;
        pointer.enabled=Slots>=2 && fox>=0 && !(s.arts[0].special && s.arts[0].left>0) && s.phase==0 && s.transition==0;
        reticle.enabled=false;
        if(pointer.enabled) {
            Vector2 p=bodies[fox].position;
            Vector2 dir=s.sight.sqrMagnitude>.1f?s.sight:Vector2.right;
            int id=Trace(p,dir,out var target);
            pointer.transform.position=p+dir*(1.22f+.04f*Mathf.Sin(s.time*7));
            reticle.enabled=id!=NoTarget;
            reticle.transform.position=target;
            reticle.color=pointer.color=Ink(id<NoTarget?"FF566F":s.nextLink==0?"65FFFF":"FFB565");
        }
        shotLine.enabled=s.rayLife>0;
        if(shotLine.enabled) {
            Vector2 d=s.rayTo-s.rayFrom;
            shotLine.sprite=bolts[(int)(s.time*30)%4];
            shotLine.transform.position=(s.rayFrom+s.rayTo)*.5f;
            shotLine.transform.rotation=Quaternion.Euler(0,0,Mathf.Atan2(d.y,d.x)*Mathf.Rad2Deg);
            shotLine.transform.localScale=new Vector3(d.magnitude/8,s.rayLife*4,1);
        }
    }
}
