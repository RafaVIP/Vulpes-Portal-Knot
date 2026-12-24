using System.Collections.Generic;
using UnityEngine;

public partial class KnotGame
{
    // Reuse the dynamic grids across rooms. Only visible creatures need joint updates.
    readonly List<PoseMesh> foeRigs=new List<PoseMesh>();
    void PrepareFoe(Threat t,int index)
    {
        while(foeRigs.Count<=index) foeRigs.Add(new PoseMesh(false));
        var rig=t.rig=foeRigs[index];
        var child=new GameObject("Movimiento");
        child.transform.SetParent(t.body.transform,false);
        child.AddComponent<MeshFilter>().sharedMesh=rig.mesh;
        rig.actor=child.AddComponent<MeshRenderer>();
        rig.material.SetFloat("_DetailBias",-.35f);
        rig.actor.sharedMaterial=rig.material;
        rig.actor.sortingOrder=t.body.sortingOrder;
        rig.actor.enabled=false;
        t.clock=index*1.73f;
    }

    public readonly struct FoePose
    {
        readonly Species kind;
        readonly float beat,lag,breath,charge,thrust,rest;
        public FoePose(int type,float time,float charge,float thrust,float rest)
        {
            kind=(Species)type;
            float frequency=kind switch {Species.Bat=>17,Species.Boar=>9,Species.Wolf=>11,Species.Jelly=>5,_=>4};
            beat=Mathf.Sin(time*frequency);
            lag=Mathf.Sin(time*frequency-.92f);
            breath=Mathf.Sin(time*3.7f);
            this.charge=charge; this.thrust=thrust; this.rest=rest;
        }

        // Sprite coordinates run from the feet to the head. The source faces left.
        public Vector2 Point(Vector2 p)
        {
            float x=p.x,y=p.y;
            float torso=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.08f,.53f,y));
            float dx=.035f*charge-.052f*thrust;
            float dy=.009f*breath-.043f*charge+.026f*thrust-.031f*rest;
            float stride=1-.8f*Mathf.Max(charge,rest);
            if(kind==Species.Bat) {
                float span=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.12f,.46f,Mathf.Abs(x-.5f)));
                float flap=Mathf.Lerp(beat,lag,span)*stride;
                p.y+=span*(.085f*flap-.044f*thrust)-.013f*beat;
                p.x-=(x-.5f)*span*.06f*flap*flap;
            } else if(kind==Species.Wolf || kind==Species.Boar) {
                float fore=Mathf.SmoothStep(-1,1,Mathf.InverseLerp(.36f,.61f,x));
                float swing=beat*stride*fore;
                float paw=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.1f,.38f,y));
                p.x+=paw*swing*(kind==Species.Wolf?.053f:.034f);
                p.y+=paw*.03f*Mathf.Max(0,lag*fore)*stride;
                dy+=.014f*stride*(1-2*beat*beat);
                if(kind==Species.Wolf) p.y+=.037f*lag*torso*Mathf.InverseLerp(.68f,.96f,x);
            } else {
                float fringe=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.06f,.51f,y));
                float wave=Mathf.Lerp(beat,lag,fringe);
                p.x+=fringe*(wave*.036f+thrust*.04f);
                if(kind==Species.Jelly) {
                    p.x+=(x-.5f)*torso*.054f*beat;
                    dy-=.026f*beat;
                } else dx+=.013f*lag;
            }
            return p+new Vector2(dx,dy)*torso;
        }
    }

    sealed partial class PoseMesh
    {
        Sprite previousFoe;
        public void DrawFoe(Sprite frame,FoePose pose,Color color,bool flip)
        {
            bool changed=frame!=previousFoe;
            var rect=frame.rect;
            var tex=frame.texture;
            material.SetColor("_Tint",color);
            for(int n=0;n<points.Length;n++) {
                var p=new Vector2((n%Row)/(float)N,(n/Row)/(float)N);
                if(changed) uv[n]=new Vector2((rect.x+p.x*rect.width)/tex.width,(rect.y+p.y*rect.height)/tex.height);
                var q=pose.Point(p)-Vector2.one*.5f;
                points[n]=new Vector3(flip?-q.x:q.x,q.y,0);
            }
            mesh.vertices=points;
            if(changed) {
                material.mainTexture=tex;
                mesh.uv=uv;
                mesh.bounds=new Bounds(Vector3.zero,Vector3.one*1.4f);
                previousFoe=frame;
            }
            actor.enabled=true;
        }
    }

    void AnimateFoe(Threat t,Foe f,int index)
    {
        bool stunned=f.Stunned(s.time);
        float dt=paused || lost || Blizzard || s.freeze>0 || s.phase!=0 || stunned?0:Mathf.Min(Time.deltaTime,.08f);
        t.clock+=dt*EnemySpeed(s.levelId);
        float Ease(float value,bool active,float rate) => Mathf.Lerp(value,active?1:0,1-Mathf.Exp(-rate*dt));
        t.charge=Ease(t.charge,f.cycle==Warning,11);
        t.thrust=Ease(t.thrust,f.cycle==Strike,18);
        t.rest=Ease(t.rest,f.cycle==Recover || f.cycle==Stagger,10);
        Vector2 d=f.pos-(Vector2)view.transform.position;
        if(Mathf.Abs(d.y)>view.orthographicSize+2 || Mathf.Abs(d.x)>view.orthographicSize*view.aspect+2) {
            t.rig.actor.enabled=false;
            return;
        }
        var body=t.body;
        if(f.cycle==Patrol) {
            float direction=Cathedral?f.pos.x-body.transform.position.x:Mathf.Cos(s.foeTime*EnemySpeed(s.levelId)*1.8f+index);
            if(Mathf.Abs(direction)>.001f) body.flipX=direction>0;
        } else if(f.cycle==Warning || f.cycle==Strike) body.flipX=f.target.x>f.start.x;
        // In the crouched boar cell the hooves sit higher than in the walk cycle.
        float ground=t.kind==Species.Boar && (f.cycle==Recover || f.cycle==Stagger)?-.16f:0;
        if(t.kind==Species.Wolf && !Cathedral) {
            ground=f.cycle switch {
                Patrol=>.043f, Warning=>.078f,
                Recover or Stagger=>-.075f*Mathf.Clamp01(1-Vector2.Distance(f.pos,Perch(t))),
                _=>0
            };
        }
        body.transform.position=f.pos+Vector2.up*ground;
        int frame=f.cycle switch {Patrol=>0,Warning=>1,Strike=>2,_=>3};
        var tint=stunned?Ink("FFDA78"):f.cycle==Stagger?Color.cyan:
            Color.Lerp(Color.white,Color.red,t.charge*(.44f+.23f*Mathf.Sin(t.clock*15)));
        var pose=new FoePose((int)t.kind,t.clock,t.charge,t.thrust,t.rest);
        t.rig.DrawFoe(enemies[(int)t.kind,frame],pose,tint,body.flipX);
    }
}
