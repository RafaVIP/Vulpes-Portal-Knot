using UnityEngine;
using System.Collections.Generic;

public partial class KnotGame
{
    Sprite whirl,ember,shock,streak;
    readonly Sprite[] bolts=new Sprite[4];
    readonly List<(SpriteRenderer frame,SpriteRenderer core)> rifts=new();
    void RiftArt()
    {
        HostileArt(); whirl=Effect(384,384,(x,y)=>{
            var p=new Vector2(x-191.5f,y-191.5f)/191;
            float r=p.magnitude;
            if(r>1) return Color.clear;
            float a=Mathf.Atan2(p.y,p.x);
            float wave=Mathf.Sin(4*a+13*r+Mathf.Sin(3*a-6*r));
            float glow=Mathf.Pow(.5f+.5f*wave,4);
            Color c=Color.Lerp(new Color(.03f,.09f,.53f),new Color(.02f,.84f,1),.22f+.54f*r+.25f*wave);
            return Color.Lerp(c,new Color(.8f,1,1),.84f*glow+Mathf.Pow(r,14));
        });
        ember=Effect(64,64,(x,y)=>{
            float r=new Vector2(x-32,y-32).magnitude/32;
            return Color.Lerp(Color.white,new Color(1,.36f,.04f,0),r*r);
        });
        streak=Effect(192,96,(x,y)=>{
            float u=(x+.5f)/192;
            float cross=Mathf.Abs((y-47.5f)/48);
            float width=Mathf.Sin(u*Mathf.PI)*(.32f+.65f*u);
            float light=Mathf.Clamp01(1-cross/(width+.001f));
            return new Color(1,1,1,light*light*Mathf.Sin(u*Mathf.PI));
        });
        shock=Effect(192,192,(x,y)=>{
            float d=new Vector2(x-96,y-96).magnitude*.5f;
            return new Color(1,1,1,Mathf.Clamp01(1-Mathf.Abs(d-41)*.23f));
        });
        for(int j=0;j<4;j++) bolts[j]=Effect(1024,128,(x,y)=>{
            float phase=x*.037f-j*Mathf.PI*.5f;
            float v=y-63.5f;
            float wave=Mathf.Sin(phase)*23*Mathf.Sin(x*Mathf.PI/1024);
            float d=Mathf.Min(Mathf.Abs(v)/7,Mathf.Abs(Mathf.Abs(v)-Mathf.Abs(wave))/4);
            return Ribbon(d,new Color(.46f,.19f,1),new Color(.68f,1,1));
        });
    }
    void Vortex(SpriteRenderer frame)
    {
        var oval=new GameObject("Boca dimensional").transform;
        oval.SetParent(frame.transform,false);
        oval.localScale=new Vector3(.42f,.66f,1);
        var core=Shape("Corriente",default,1,1,"FFFFFF",frame.sortingOrder+1);
        core.sprite=whirl;
        core.sharedMaterial=current;
        core.color=Color.Lerp(frame.color,Ink("70BEFF"),.52f);
        core.transform.SetParent(oval,false);
        rifts.Add((frame,core));
    }
    void Swirl()
    {
        current.SetFloat("_Clock",s.weatherTime);
        flame.SetFloat("_Clock",s.weatherTime);
        foreach(var r in rifts) {
            r.core.enabled=r.frame.enabled;
            r.core.transform.localRotation=Quaternion.Euler(0,0,-114*s.weatherTime);
            r.core.transform.localScale=Vector3.one*(.96f+.04f*Mathf.Sin(4*s.weatherTime));
        }
    }
    static readonly string[] energy={"F969FF","FFD466","FF722E","74F8FF","BA92FF"};
    // Bake the contours once. The bright head stays on the simulated projectile.
    readonly Sprite[,] hostileArt=new Sprite[6,4];
    readonly Sprite[] acidWave=new Sprite[4], fireball=new Sprite[4], venom=new Sprite[4];
    static Color EnergyBand(float d,Color edge,Color light)
    {
        if(d>=2) return Color.clear;
        if(d<.32f) return Color.Lerp(Color.white,light,Mathf.SmoothStep(0,1,(d-.16f)/.16f));
        if(d<1) return Color.Lerp(light,edge,(d-.32f)/.68f);
        edge.a=(2-d)*(2-d);
        return edge;
    }
    Sprite Comet(Color edge,Color light,float phase)
    {
        return Effect(400,160,(x,y)=>{
            float a=(x-319.5f)/80f,b=(y-79.5f)/80f;
            float d=Mathf.Sqrt(a*a+b*b)/.68f;
            if(a<0) {
                float w=1+a*.25f;
                float curl=Mathf.Sin(5*a+phase)*.19f*(1-w);
                float tail=Mathf.Abs(b-curl)/(.01f+w*w*.58f);
                float fork=Mathf.Abs(Mathf.Abs(b+curl)-w*(.52f+.12f*Mathf.Sin(a*8+phase)))/(.01f+.12f*w);
                d=Mathf.Min(d,Mathf.Min(tail,fork)+1-w);
            }
            return EnergyBand(d,edge,light);
        });
    }
    void HostileArt()
    {
        Color lime=Ink("BDFF38"),acid=Ink("008E60");
        string[] rim={"AC0086","EF420B","FF3800","0065EC","7320EE","008E60"};
        for(int j=0;j<4;j++) {
            float phase=j*Mathf.PI*.5f;
            fireball[j]=Comet(Ink("F62308"),Ink("FFCA28"),phase);
            venom[j]=Comet(acid,lime,phase);
            acidWave[j]=Effect(768,768,(x,y)=>{
                // Work in the original 192-unit space to preserve the collision radius.
                var p=new Vector2(x-383.5f,y-383.5f)*.25f;
                float r=p.magnitude;
                if(r<64 || r>96) return Color.clear;
                float a=Mathf.Atan2(p.y,p.x);
                float teeth=Mathf.Pow(.5f+.5f*Mathf.Sin(27*a+phase),6);
                float band=r-82+1.6f*Mathf.Sin(9*a+phase);
                return EnergyBand(Mathf.Min(Mathf.Abs(band)/(3+3*teeth),
                    .56f+Mathf.Abs(band+7+4*Mathf.Sin(6*a-phase))/3),acid,lime);
            });
            for(int k=0;k<6;k++) {
                if(k==2) continue;
                Color edge=Ink(rim[k]),light=k==5?lime:Ink(energy[k]);
                if(k==4) {
                    hostileArt[k,j]=Effect(1024,128,(px,py)=>{
                        float x=(px+.5f)*.375f,y=(py+.5f)*.375f;
                        float arc=8*Mathf.Sin(x*.052f+phase)+4*Mathf.Sin(x*.19f-phase);
                        float a=y-24-2*Mathf.Sin(x*.12f+phase);
                        float jag=3*Mathf.Sin(x*.51f+phase);
                        return EnergyBand(Mathf.Min(Mathf.Abs(a)/(5+jag*.6f),
                            Mathf.Abs(Mathf.Abs(a)-10-arc*.55f-jag)/2),edge,light);
                    });
                    continue;
                }
                int size=k==(int)Species.Doctor?512:320;
                hostileArt[k,j]=Effect(size,size,(x,y)=>{
                    var p=new Vector2(x+.5f-size*.5f,y+.5f-size*.5f)*(112f/size);
                    float r=p.magnitude;
                    if(r<12 || r>56) return Color.clear;
                    float a=Mathf.Atan2(p.y,p.x);
                    float taper=Mathf.Clamp01(1-Mathf.Abs(a)/(k==5?1.88f:1.52f));
                    if(taper==0) return Color.clear;
                    float notch=Mathf.Sin(19*a+phase)+.6f*Mathf.Sin(37*a-phase);
                    float band=r-44+notch*(1-taper);
                    float width=.1f+taper*(5+notch);
                    float d=Mathf.Abs(band)/width;
                    if(k==3) d=Mathf.Min(d,Mathf.Min(Mathf.Abs(band+9),Mathf.Abs(band+18))/width)*1.55f;
                    else if(k==1) d=Mathf.Abs(band+10*Mathf.Abs(Mathf.Sin(3*a)))/width;
                    else d=Mathf.Min(d,.38f+Mathf.Abs(band+9+3*notch)/(width*.58f));
                    return EnergyBand(d,edge,light);
                });
            }
        }
    }
    int EnergyFrame => (int)(s.foeTime*18)&3;
    static float Bearing(Vector2 v) => Mathf.Atan2(v.y,v.x)*Mathf.Rad2Deg;
    static void Fly(SpriteRenderer shot,Sprite sprite,Vector2 point,Vector2 velocity,float height)
    {
        shot.sprite=sprite;
        shot.color=Color.white;
        shot.transform.position=point-velocity.normalized*(.75f*height);
        shot.transform.rotation=Quaternion.Euler(0,0,Bearing(velocity));
        shot.transform.localScale=Vector3.one*height;
    }

    void AttackFX(Threat t,Foe f)
    {
        bool fire=f.cycle==Strike && !f.Stunned(s.time);
        float age=1.8f-.08f*s.levelId-f.timer;
        bool impact=f.cycle==Recover && age<.35f;
        // During wind-up only the monster itself signals the attack.
        if(!fire && !impact) {
            foreach(var part in t.trail) part.enabled=false;
            return;
        }
        float u=1-Mathf.Clamp01(f.timer/StrikeDuration(t.kind));
        var color=Ink(f.reflected?"65FFFF":energy[(int)t.kind]);
        var dir=f.target-f.start;
        if(fire && t.kind==Species.Jelly) {
            t.aim.enabled=true;
            t.aim.sprite=hostileArt[(int)t.kind,EnergyFrame];
            t.aim.color=Color.white;
            t.aim.transform.position=(f.start+f.target)*.5f;
            t.aim.transform.localScale=new Vector3(dir.magnitude/8,1.08f,1);
            t.aim.transform.rotation=Quaternion.Euler(0,0,Mathf.Atan2(dir.y,dir.x)*Mathf.Rad2Deg);
        }
        t.shot.enabled=true;
        bool flame=t.kind==Species.Lantern;
        if(impact || t.kind==Species.Jelly) {
            t.shot.sprite=shock;
            t.shot.transform.position=impact?f.target:f.start;
            t.shot.transform.localScale=Vector3.one*(impact?.6f+age*6:1.35f);
            color.a=impact?1-age/.35f:.78f;
            t.shot.color=color;
        } else if(flame) {
            Fly(t.shot,fireball[EnergyFrame],Shot(f,u),dir+Vector2.up*(4.4f*(1-2*u)),.95f);
        } else {
            float angle=Bearing(dir);
            if(t.kind==Species.Wolf) angle=Bearing(dir+Vector2.up*(8*(1-2*u)));
            if(t.kind!=Species.Boar) angle+=Mathf.Sign(dir.x)*Mathf.Lerp(38,-38,u);
            t.shot.sprite=hostileArt[(int)t.kind,EnergyFrame];
            t.shot.transform.position=f.pos;
            t.shot.transform.rotation=Quaternion.Euler(0,0,angle);
            t.shot.transform.localScale=Vector3.one*(2.05f+.32f*Mathf.Sin(u*Mathf.PI));
            t.shot.color=Color.white;
        }
        color.a=1;
        for(int i=0;i<t.trail.Length;i++) {
            var part=t.trail[i];
            part.enabled=true;
            float z=(i+1)/10f;
            float v=Mathf.Max(0,u-z*.31f);
            Vector2 p=Vector2.Lerp(f.start,f.target,v);
            if(t.kind==Species.Wolf) p.y+=8*v*(1-v);
            if(t.kind==Species.Lantern) p=Shot(f,v);
            float size=.55f*(1-z);
            if(fire && t.kind==Species.Jelly || impact) {
                float a=i*2.4f+s.weatherTime*4;
                p=(impact?f.target:f.pos)+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*(impact?age*3:.6f);
                size=impact?.38f*(1-age/.35f):.21f;
            } else if(fire && t.kind==Species.Boar) p.y-=.45f;
            bool wake=!impact && !flame && t.kind!=Species.Jelly;
            part.sortingOrder=4;
            part.sprite=flame && !impact?ember:streak;
            part.transform.position=p;
            part.transform.localScale=new Vector3(size*(wake?1.55f:.88f),size*(wake?.78f:.59f),1);
            var tangent=t.kind==Species.Wolf?dir+Vector2.up*(8*(1-2*v)):dir;
            part.transform.rotation=Quaternion.Euler(0,0,impact?(i*2.4f+s.weatherTime*4)*Mathf.Rad2Deg:Bearing(tangent));
            color.a=impact?Mathf.Clamp01(1-age/.35f):wake?.8f*(1-z)*Mathf.Clamp01(v*12):1;
            part.color=color;
        }
    }
}
