using UnityEngine;
using System.Collections.Generic;

public partial class KnotGame
{
    Sprite whirl,ember,shock;
    readonly Sprite[] bolts=new Sprite[4];
    readonly List<(SpriteRenderer frame,SpriteRenderer core)> rifts=new();
    void RiftArt()
    {
        whirl=Paint(144,144,(x,y)=>{
            var p=new Vector2(x-71.5f,y-71.5f)/71;
            float r=p.magnitude;
            if(r>1) return Color.clear;
            float a=Mathf.Atan2(p.y,p.x);
            float wave=Mathf.Sin(4*a+13*r+Mathf.Sin(3*a-6*r));
            float glow=Mathf.Pow(.5f+.5f*wave,4);
            Color c=Color.Lerp(new Color(.03f,.09f,.53f),new Color(.02f,.84f,1),.22f+.54f*r+.25f*wave);
            return Color.Lerp(c,new Color(.8f,1,1),.84f*glow+Mathf.Pow(r,14));
        });
        ember=Paint(64,64,(x,y)=>{
            float r=new Vector2(x-32,y-32).magnitude/32;
            return Color.Lerp(Color.white,new Color(1,.36f,.04f,0),r*r);
        });
        shock=Paint(96,96,(x,y)=>{
            float d=new Vector2(x-48,y-48).magnitude;
            return new Color(1,1,1,Mathf.Clamp01(1-Mathf.Abs(d-41)*.23f));
        });
        for(int j=0;j<4;j++) bolts[j]=Paint(384,48,(x,y)=>{
            float path=24+Mathf.Sin(x*.16f+j)*4+(Mathf.PerlinNoise(x*.10f,j+2)-.5f)*27;
            float d=Mathf.Abs(y-path);
            float side=Mathf.Abs(y-24-14*Mathf.Sin(x*.06f+j));
            if(d<2 || side<1) return Color.white;
            return new Color(.55f,.31f,1,Mathf.Clamp01(1.15f-d*.07f));
        });
    }
    void Vortex(SpriteRenderer frame)
    {
        var oval=new GameObject("Boca dimensional").transform;
        oval.SetParent(frame.transform,false);
        oval.localScale=new Vector3(.42f,.66f,1);
        var core=Shape("Corriente",default,1,1,"FFFFFF",frame.sortingOrder+1);
        core.sprite=whirl;
        core.transform.SetParent(oval,false);
        rifts.Add((frame,core));
    }
    void Swirl()
    {
        foreach(var r in rifts) {
            r.core.enabled=r.frame.enabled;
            r.core.transform.localRotation=Quaternion.Euler(0,0,-114*s.weatherTime);
            r.core.transform.localScale=Vector3.one*(.96f+.04f*Mathf.Sin(4*s.weatherTime));
        }
    }
    static readonly string[] energy={"F969FF","FFD466","FF722E","74F8FF","BA92FF"};
    void AttackFX(Threat t,Foe f)
    {
        bool warn=f.cycle==Warning, fire=f.cycle==Strike;
        float u=1-Mathf.Clamp01(f.timer/durations[(int)t.kind]);
        float age=1.8f-.08f*s.levelId-f.timer;
        bool impact=f.cycle==Recover && age<.35f;
        var color=Ink(f.reflected?"65FFFF":energy[(int)t.kind]);
        var dir=f.target-f.start;
        if(fire && t.kind==Species.Eye) {
            t.aim.enabled=true;
            t.aim.sprite=bolts[(int)(s.weatherTime*30)%4];
            t.aim.transform.position=(f.start+f.target)*.5f;
            t.aim.transform.localScale=new Vector3(dir.magnitude/8,1.08f,1);
            t.aim.transform.rotation=Quaternion.Euler(0,0,Mathf.Atan2(dir.y,dir.x)*Mathf.Rad2Deg);
        }
        if(fire || impact || warn) {
            t.shot.enabled=true;
            bool flame=t.kind==Species.Lantern;
            t.shot.sprite=impact || warn?shock:flame?ember:halo;
            t.shot.transform.position=warn || impact?f.target:flame?Shot(f,u):f.pos;
            float size=impact?.6f+age*6:warn?.78f+.4f*f.timer:flame?.85f:1.9f;
            t.shot.transform.localScale=Vector3.one*size;
            if(!flame) color.a=.46f;
            t.shot.color=impact?new Color(color.r,color.g,color.b,1-age/.35f):warn?Ink("FFBC6E"):flame?Color.white:color;
        }
        color.a=1;
        for(int i=0;i<t.trail.Length;i++) {
            var part=t.trail[i];
            part.enabled=warn || fire || impact;
            if(!part.enabled) continue;
            float z=(i+1)/10f;
            float v=warn?z:Mathf.Max(0,u-z*.31f);
            Vector2 p=Vector2.Lerp(f.start,f.target,v);
            if(t.kind==Species.Wolf) p.y+=8*v*(1-v);
            if(t.kind==Species.Lantern) p=Shot(f,v);
            float size=warn?.11f+.045f*Mathf.Sin(s.weatherTime*15-i):.55f*(1-z);
            if(fire && t.kind==Species.Eye || impact) {
                float a=i*2.4f+s.weatherTime*4;
                p=(impact?f.target:f.pos)+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*(impact?age*3:.6f);
                size=.17f;
            } else if(fire && t.kind==Species.Beetle) p.y-=.45f;
            part.sprite=warn || t.kind==Species.Wolf?crystal:ember;
            part.transform.position=p;
            part.transform.localScale=Vector3.one*size;
            part.transform.rotation=Quaternion.Euler(0,0,45+i*90+s.weatherTime*180);
            part.color=warn?Ink("FFC680"):color;
        }
    }
}
