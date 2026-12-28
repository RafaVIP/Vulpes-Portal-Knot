using UnityEngine;

public partial class KnotGame
{
    readonly SpriteRenderer[] mouths=new SpriteRenderer[2];
    SpriteRenderer pointer,reticle,shotLine,castGlow;
    const float LinkDuration=.43f,LinkWindup=.12f;
    readonly Sprite[] linkPoses=new Sprite[4];
    // Portal row of Cast0, in local pixels measured from each top-left corner.
    static readonly Vector2[] bootPixel={new(177,294),new(171,294),new(165,294),new(167,294)};
    static readonly Vector2[] glovePixel={new(210,137),new(292,111),new(222,32),new(254,280)};
    const float LinkPixels=FoxCell/FoxScale;
    public static Vector2 PortalAxis(Vector2 aim) =>
        aim.sqrMagnitude>.0001f?aim.normalized:Vector2.right;
    static int LinkFrame(Vector2 axis) => Mathf.Abs(axis.x)>=Mathf.Abs(axis.y)?1:axis.y>0?2:3;
    public static Vector2 LinkPalm(int frame,float side) =>
        Vector2.down*.51f+Vector2.Scale(glovePixel[frame]-bootPixel[frame],new Vector2(side,-1))/LinkPixels;
    static string LinkInk(int slot) => slot==0?"65FFFF":"FFB565";
    bool CastingLink(int i) => s.linkPoseLeft>0 && i==s.castOwner && Hero(i)==0 &&
        s.transition==0 && s.arts[0].left<=0;
    int CurrentGlove => s.linkPoseLeft>LinkDuration-LinkWindup+.035f || s.linkPoseLeft<.075f?0:LinkFrame(s.castAxis);
    void BeginLinkPose(int i)
    {
        s.castOwner=i;
        s.castAxis=PortalAxis(s.sight);
        s.castSide=s.castAxis.x!=0?Mathf.Sign(s.castAxis.x):(left[i]?-1:1);
        s.castSlot=s.nextLink;
        s.linkPoseLeft=LinkDuration;
        s.rayLife=0;
        s.flash[i]=.09f;
    }
    void AdvanceLinkPose(float dt)
    {
        if(s.linkPoseLeft<=0) return;
        if(!CastingLink(s.castOwner)) { s.linkPoseLeft=s.rayLife=0; return; }
        bool winding=s.linkPoseLeft>LinkDuration-LinkWindup;
        s.linkPoseLeft=Mathf.Max(0,s.linkPoseLeft-dt);
        if(winding && s.linkPoseLeft<=LinkDuration-LinkWindup)
            Shoot(s.castOwner,s.castAxis);
    }
    void DrawLinkPose(int i)
    {
        int frame=CurrentGlove;
        float age=LinkDuration-s.linkPoseLeft;
        var skin=skins[i];
        skin.sprite=linkPoses[frame];
        skin.flipX=s.castSide<0;
        skin.transform.localRotation=Quaternion.identity;
        skin.transform.localScale=Vector3.one*FoxScale;
        skin.transform.localPosition=Vector3.down*.51f;
        var point=bodies[i].position+LinkPalm(frame,s.castSide);
        castGlow.transform.position=point;
        castGlow.transform.localScale=Vector3.one*(.38f+.65f*Mathf.Exp(-Mathf.Abs(age-LinkWindup)*11));
        var tint=Ink(LinkInk(s.castSlot));
        tint.a=Mathf.Clamp01((s.linkPoseLeft-.07f)*8);
        castGlow.color=tint;
    }
    void MakeLinks()
    {
        for(int i=0;i<2;i++) {
            var r=mouths[i]=Shape("Enlace",default,2.25f,2.2f,i==0?"62FAFF":"FF9858",2);
            r.sprite=arch; Vortex(r);
        }
        castGlow=Shape("Luz de la palma",default,1,1,"FFFFFF",9);
        castGlow.sprite=halo;
        pointer=Shape("Orbe guía",default,.43f,.43f,"67EFFF",9);
        pointer.sprite=ember;
        reticle=Shape("Punto de impacto",default,.55f,.55f,"FFFFFF",8);
        reticle.sprite=shock;
        shotLine=Shape("Descarga",default,1,1,"8BFAFF",8);
    }
    public const float PortalRange=6f;
    const int NoTarget=-1;
    int Trace(Vector2 origin,Vector2 dir,out Vector2 hit)
    {
        float best=PortalRange;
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
            if(!f.solid.enabled) continue;
            if(f.kind=="r"){
                // Intersect the sloping ice itself, not its horizontal bounding rectangle.
                Vector2 normal=f.root.up,centre=f.root.position;
                float speed=Vector2.Dot(dir,normal);
                if(Mathf.Abs(speed)<.0001f) continue;
                float distance=Vector2.Dot(centre-origin,normal)/speed;
                if(distance>=0 && distance<best && Mathf.Abs((origin+dir*distance).x-centre.x)<=f.width*.5f){
                    index=j;best=distance;
                }
            } else Floor(j,f.root.position,f.solid.size.x);
        }
        if(rail) Floor(surfaces.Count,RailPosition,2);
        hit=origin+dir*best;
        return index;
    }
    Vector2 Base(int index)=>index==surfaces.Count?RailPosition:(Vector2)surfaces[index].root.position;
    bool OpenLink(int j) {
        int index=s.floorId[j]-1;
        return index>=0 && (index==surfaces.Count?rail!=null:index<surfaces.Count && surfaces[index].solid.enabled);
    }
    Vector2 PortalPoint(int id,float offset)
    {
        float rise=id<surfaces.Count && surfaces[id].kind=="r"?-5*offset/surfaces[id].width:0;
        return Base(id)+new Vector2(offset,1.02f+rise);
    }
    Vector2 Mouth(int j)=>PortalPoint(s.floorId[j]-1,s.offset[j]);
    void Shoot(int i,Vector2 dir)
    {
        var start=bodies[i].position+LinkPalm(LinkFrame(dir),s.castSide);
        int id=Trace(start,dir,out var point);
        s.rayFrom=start; s.rayTo=point; s.rayLife=.16f;
        s.flash[i]=.09f;
        if(id==NoTarget) return;
        int j=s.nextLink,other=1-j;
        float bound=id==surfaces.Count?.55f:Mathf.Max(0,surfaces[id].width*.48f-.41f);
        float offset=Mathf.Clamp(point.x-Base(id).x,-bound,bound);
        var goal=PortalPoint(id,offset);
        if(j==1 && OpenLink(other) && Vector2.Distance(goal,Mouth(other))<1.1f) return;
        if(!s.PlacePortal(id+1,offset)) return;
        Tone(j==0?1.4f:1.8f);
    }
    void Traverse()
    {
        if(!OpenLink(0) || !OpenLink(1)) return;
        for(int i=0;i<party;i++) {
            Vector2 p=bodies[i].position;
            int j=Vector2.Distance(p,Mouth(0))<.89f?0:Vector2.Distance(p,Mouth(1))<.89f?1:-1;
            if(j<0 || flight) continue;
            var dest=Mouth(1-j)-Vector2.up*.44f;
            if(BlockedCrossing(p,dest)) continue;
            if(plan!=null && !solo && Vector2.Distance(bodies[1-i].position,p)<2.5f){
                var partner=dest+Vector2.right*(i==0?.45f:-.45f);
                bodies[1-i].position=s.position[1-i]=partner;
                bodies[1-i].linearVelocity=s.velocity[1-i]=Vector2.zero;
            }
            bodies[i].position=s.position[i]=dest;
            var velocity=bodies[i].linearVelocity;
            velocity.y=Mathf.Max(0,velocity.y);
            bodies[i].linearVelocity=s.velocity[i]=velocity;
            s.flash[i]=.29f;
            s.linkPoseLeft=s.rayLife=0;
            s.ConsumePortalPair();
            Tone(1.65f);
            return;
        }
    }
    void DrawLinks()
    {
        for(int j=0;j<2;j++) {
            mouths[j].enabled=OpenLink(j);
            if(mouths[j].enabled) mouths[j].transform.position=Mouth(j);
        }
        int fox=Hero(0)==0?0:party==2 && Hero(1)==0?1:-1;
        castGlow.enabled=fox>=0 && CastingLink(fox);
        if(castGlow.enabled) DrawLinkPose(fox);
        pointer.enabled=!castGlow.enabled && Slots>=2 && fox>=0 && !(s.arts[0].special && s.arts[0].left>0) && s.phase==0 && s.transition==0;
        reticle.enabled=false;
        if(pointer.enabled) {
            Vector2 p=bodies[fox].position;
            Vector2 dir=PortalAxis(s.sight);
            float side=dir.x!=0?Mathf.Sign(dir.x):(left[fox]?-1:1);
            Vector2 palm=p+LinkPalm(LinkFrame(dir),side);
            int id=Trace(palm,dir,out var target);
            pointer.transform.position=palm+dir*(.42f+.04f*Mathf.Sin(s.time*7));
            reticle.enabled=id!=NoTarget;
            reticle.transform.position=target;
            reticle.color=pointer.color=Ink(LinkInk(s.nextLink));
        }
        shotLine.enabled=castGlow.enabled && s.rayLife>0;
        if(shotLine.enabled) {
            Vector2 start=bodies[fox].position+LinkPalm(CurrentGlove,s.castSide);
            Vector2 d=s.rayTo-s.rayFrom;
            shotLine.color=Ink(LinkInk(s.castSlot));
            shotLine.sprite=bolts[(int)(s.time*30)%4];
            shotLine.transform.position=start+d*.5f;
            shotLine.transform.rotation=Quaternion.Euler(0,0,Mathf.Atan2(d.y,d.x)*Mathf.Rad2Deg);
            shotLine.transform.localScale=new Vector3(d.magnitude/8,s.rayLife*4,1);
        }
    }
}
