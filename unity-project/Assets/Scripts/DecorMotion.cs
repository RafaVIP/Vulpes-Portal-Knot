using UnityEngine;
using M = KnotGame.MotionKind;

public partial class KnotGame {
    void AnimateDecorations(float clock) {
        if(!decorWind || ornaments.Count==0) return;
        decorWind.SetFloat("_Clock",clock);
        bool linked=s.portalProtection>0 || s.linkPoseLeft>0 || s.nextLink!=0 || Full;
        foreach(var o in ornaments) {
            M m=o.kind;
            float radius=o.span;
            var tr=o.body.transform;
            var worldHome=tr.parent.TransformPoint(o.home);
            if(Mathf.Abs(worldHome.x-transform.position.x)>view.orthographicSize*view.aspect+6 ||
                Mathf.Abs(worldHome.y-transform.position.y)>view.orthographicSize+7) continue;
            bool stepped=false,struck=false;
            for(int j=0;j<party;j++){
                Vector2 d=s.position[j]-(Vector2)worldHome;
                stepped|=Mathf.Abs(d.x)<.44f*radius+.34f && Mathf.Abs(d.y)<radius*.5f+.74f;
                struck|=s.arts[Hero(j)].left>0 && d.sqrMagnitude<6.25f;
            }
            bool react=m switch {
                M.Gong or M.Bell or M.Barrel or M.Crate=>struck,
                M.Door or M.Gate or M.Wheel or M.Trigger=>linked || stepped,
                M.Mirror=>s.rayLife>0 || s.mirror>0,
                _=>stepped
            };
            if(react && !o.touching && clock-o.last>.5f){
                o.last=clock;
                if(m is M.Gong or M.Bell) Tone(m==M.Gong?.68f:1.46f);
            }
            o.touching=react;
            float t=clock+o.offset,age=clock-o.last,hit=Mathf.Clamp01(1-age*2);
            float a=Mathf.Sin(t*1.8f),cycle=Mathf.Repeat(t*.54f,1),pulse=.5f+.5f*a;
            float x=0,y=0,angle=0,sx=1,sy=1,lit=.45f+.4f*pulse,alpha=1;
            float flicker=.79f+.13f*Mathf.Sin(11*t)+.08f*Mathf.Cos(17*t);
            switch(m) {
                case M.Bell: case M.Gong:
                    angle=(m==M.Bell?4*a:0)+hit*18*Mathf.Sin(26*age);lit=hit;break;
                case M.Lantern: case M.Swing: case M.Chain: case M.Incense:
                    angle=a*(m==M.Incense?20:m==M.Swing?13:5);lit=flicker;break;
                case M.Tick: angle=0;lit=.5f;break;
                case M.Cord: x=.018f*Mathf.Sin(24*t)*Mathf.Pow(pulse,4);break;
                case M.Rope: case M.Vine: y=stepped?-.09f:0;y+=.08f*hit*Mathf.Sin(age*19);break;
                case M.Flower: case M.Bounce: case M.Buoy:
                    sy=1+.04f*a-.3f*hit;sx=1+.2f*hit;y=(sy-1)*.3f*radius;
                    if(m==M.Buoy)y+=.15f*a;lit=.24f+.76f*hit;break;
                case M.Crack: case M.Push:
                    x=hit*.05f*Mathf.Sin(57*age);lit=hit;
                    if(m==M.Crack && stepped) {alpha=1-.82f*Mathf.SmoothStep(0,1,age-.35f);lit=1-alpha;}
                    break;
                case M.Mirror: lit=.17f+hit;break;
                case M.Portal: lit=linked?1:0;break;
                case M.Gem: case M.Tile: lit=linked?1:.24f;y=linked?.08f:0;break;
                case M.Halo: case M.Seal: lit=linked?1:.38f+.26f*Mathf.Sin(t*(Full?2:6)); break;
                case M.Orbit: x=.42f*Mathf.Cos(t);y=.28f*Mathf.Sin(t);break;
                case M.Spin: angle=clock*(o.id==32?-56:16); if(o.id!=32)y=.08f*a;break;
                case M.Vane: sx=Mathf.Cos(t*.9f+Mathf.Pow(pulse,5)*2);break;
                case M.Roll: angle=a*3;break;
                case M.Float: case M.Beacon: case M.Scroll: case M.Lily: case M.Charge:
                    y=.16f*a;if(m==M.Beacon)lit=Mathf.Pow(pulse,3);break;
                case M.Mist: case M.Blizzard: case M.Storm:
                    x=1.9f*Mathf.Sin(t*.46f);y=a*.2f;
                    if(m==M.Storm)lit=Mathf.Pow(pulse,28);break;
                case M.RailCart: x=1.55f*Mathf.Sin(t);break;
                case M.Weight: y=.75f*a;break;
                case M.Lens: angle=a*6;break;
                case M.Wheel: angle=360*Mathf.SmoothStep(0,1,age);lit=hit;break;
                case M.Valve: angle=90*Mathf.SmoothStep(0,1,cycle*6);lit=1-cycle;break;
                case M.Door: case M.Gate:
                    sx=react?1-.86f*Mathf.SmoothStep(0,1,age*2):1;lit=hit;break;
                case M.Crate: case M.Barrel:
                    lit=m==M.Barrel?pulse:hit;
                    alpha=age<1.8f?Mathf.SmoothStep(0,1,age-1):1;break;
                case M.Hammer:
                    y=.94f*(Mathf.SmoothStep(0,1,cycle*1.55f)-Mathf.SmoothStep(0,1,(cycle-.76f)*9));
                    lit=cycle>.86f?1:0;break;
                case M.Flame: case M.DarkFire: case M.Smoke: case M.Candle: lit=flicker;break;
                case M.Arc: case M.Vent: lit=Mathf.Pow(pulse,9);break;
                case M.Trigger:lit=hit;break;
            }
            if(m is M.Swing or M.Bell or M.Lantern or M.Incense or M.Chain) {
                float h=radius*o.body.sprite.bounds.size.y*.5f;
                x+=h*Mathf.Sin(angle*Mathf.Deg2Rad);y+=h*(1-Mathf.Cos(angle*Mathf.Deg2Rad));
            }
            tr.localPosition=o.home+new Vector2(x,y);
            tr.localRotation=Quaternion.Euler(0,0,angle);
            tr.localScale=new Vector3(radius*sx,radius*sy,1);
            Color baseColor=m==M.Rainbow?Color.Lerp(Color.white,Color.HSVToRGB(Mathf.Repeat(t*.14f,1),.8f,1),.72f):new Color(.94f,.9f,.99f);
            baseColor.a=alpha*(s.arena?.69f:.91f);
            o.body.color=baseColor;
            DecorDetails(o,t,hit,lit,cycle);
        }
    }
    void DecorDetails(Ornament o,float t,float hit,float lit,float cycle) {
        M m=o.kind;
        float r=o.span;
        Vector2 center=o.body.transform.localPosition;
        var tint=o.tint;
        Vector2 high=center+Vector2.up*r*(m switch {
            M.Flame or M.Smoke or M.Candle or M.DarkFire=>.22f,
            M.Beam or M.Arc or M.Beacon or M.Gem=>.38f,
            M.Current=>.4f-.8f*cycle,M.Rune=>cycle*.85f-.42f,_=>0});
        if(o.lamp) {o.lamp.transform.localPosition=high;o.lamp.intensity=.28f*lit;}
        if(o.accent) {
            var a=o.accent.transform;
            float roll=t*37,width=r*.65f,height=width,fade=lit*.6f;
            Vector2 pos=high;
            switch(m) {
                case M.Beam: case M.Rays: case M.Lantern:
                    roll=m==M.Beam?68*Mathf.Sin(t):m==M.Rays?-20:o.body.transform.localEulerAngles.z;
                    height=r*1.6f;width=r*.74f;
                    pos+=(Vector2)(Quaternion.Euler(0,0,roll)*Vector3.down*height*.5f);fade=.26f*lit;break;
                case M.Arc: width=.035f;height=r*.7f;roll=42*Mathf.Sin(t*30);fade=lit;break;
                case M.Tick: case M.Needle:
                    roll=m==M.Tick?28*Mathf.Sin(s.weatherTime*4):t*45+hit*360;
                    width=.045f;height=r*.52f;fade=.94f;
                    if(m==M.Tick) pos.x+=Mathf.Sin(roll*Mathf.Deg2Rad)*height*.38f;
                    break;
                case M.Hook:case M.Weight:
                    pos+=new Vector2(r*.24f*Mathf.Sin(t),-r*.29f);width=r*.09f;height=r*.13f;fade=.8f;roll=16*Mathf.Sin(t);break;
                case M.Gem: width=height=.31f;fade=1;pos.y+=.3f+.1f*Mathf.Sin(t*2);break;
                case M.Gong:case M.Bell:case M.Lily:
                    float wave=m==M.Lily?1-cycle:hit;width=height=r*(1-wave)*2;fade=wave;break;
                case M.Sphere: width*=Mathf.Cos(t*.9f);roll=-15*t;break;
                case M.Rotor:roll=110*t;pos.y+=r*.16f;break;
            }
            a.localPosition=pos;a.localScale=new Vector3(width,height,1);a.localRotation=Quaternion.Euler(0,0,roll);
            tint.a=fade;o.accent.color=tint;
        }
        if(!o.glow) return;
        o.glow.transform.localPosition=high;o.glow.transform.localScale=Vector3.one*r*(.61f+.42f*lit);
        tint.a=lit*.46f;o.glow.color=tint;
        for(int j=0;j<o.sparks.Length;j++) {
            var spark=o.sparks[j];
            float u=Mathf.Repeat(t*.63f+j*.381966f,1),w=Mathf.Sin(t*1.6f+j*47);
            float size=.067f,alpha=lit*Mathf.Sin(u*Mathf.PI);
            Vector2 pos=high+new Vector2(.19f*w,.52f*u)*r;
            switch(m) {
                case M.Drip:
                    float drop=Mathf.Repeat(t*.47f,1);
                    pos=high+Vector2.down*(.41f*r+drop*drop*1.25f);
                    if(j>0) {pos.x+=w*(drop-.74f);alpha=drop>.8f?1:0;} else alpha=1;
                    size=.045f+.06f*drop;break;
                case M.Cascade: pos=center+new Vector2(.17f*w,.5f-u)*r;break;
                case M.Blizzard:case M.Mist:case M.Storm:
                    pos=center+new Vector2((u-.5f)*1.5f,.27f*w)*r;size=m==M.Blizzard?.11f:.65f;break;
                case M.Wind:case M.Fountain:case M.Rays:
                    pos=center+new Vector2(.28f*w,u-.3f)*r;break;
                case M.Bonsai:pos=center+new Vector2(.36f*w,.33f-u)*r;size=.13f;break;
                case M.Steam:case M.Vent:case M.Incense:case M.Smoke:size=.6f*u+.21f;break;
                case M.Crate:case M.Barrel:case M.Flower:case M.Push:case M.Hammer:
                    float k=m==M.Hammer?Mathf.Clamp01((cycle-.86f)*7):1-hit;
                    pos=center+new Vector2(w*k,k*(1-k)-.28f)*r;alpha=1-k;size=.1f;break;
                case M.Gravel:pos=center+new Vector2(u-.5f,.34f-.65f*u)*r;break;
                case M.Rail:case M.Stars:case M.Crack:
                    pos=center+new Vector2((m==M.Stars?j*.25f-.37f:u-.5f),w*.045f)*r;
                    if(m==M.Crack) {alpha=SteppedCrack(o,j);size=.14f;}break;
                case M.Bubble:pos=center+new Vector2(.33f*w,u*.3f)*r;size=.06f+.15f*u;break;
                case M.Vortex:case M.Portal:case M.Halo:case M.Charge:
                    float phase=t*2+j*1.571f;
                    pos=center+new Vector2(Mathf.Cos(phase),Mathf.Sin(phase))*r*(m==M.Vortex?.42f*(1-u):.38f);
                    break;
                case M.DarkFire: pos.y=high.y-u*.4f*r; break;
                case M.Candle: pos.x=center.x+(j-1.5f)*r*.15f;pos.y=high.y+.05f*w;size=.14f;break;
            }
            spark.transform.localPosition=pos;
            spark.transform.localScale=Vector3.one*size;
            spark.transform.localRotation=Quaternion.Euler(0,0,t*60+j*73);
            tint.a=alpha;spark.color=tint;
        }
    }
    float SteppedCrack(Ornament o,int j)=>o.touching?Mathf.Clamp01((s.weatherTime-o.last)*4-j*.6f):0;
}
