using UnityEngine;

public partial class KnotGame
{
    Sprite dome,returnOrb;
    readonly Sprite[] guardFrames=new Sprite[4];
    static int GuardFrame(float age) => age<.13f?0:age<.34f?1:age<1.23f?2:3;
    bool MirrorActive(int i) => Hero(i)==0 && s.mirror>0;
    readonly SpriteRenderer[] shells=new SpriteRenderer[2];
    void MirrorArt()
    {
        // Project a repeating hexagonal lattice onto the front of a sphere.
        dome=Effect(512,512,(x,y)=>{
            var p=new Vector2(x-255.5f,y-255.5f)/250;
            float r=p.magnitude;
            if(r>1) return Color.clear;
            float depth=Mathf.Sqrt(1-r*r);
            var q=p*(5.8f/(1+depth));
            const float h=1.73205f;
            Vector2 Cell(float a,float b)=>new Vector2(a-Mathf.Round(a),b-h*Mathf.Round(b/h));
            var a=Cell(q.x,q.y);
            var b=Cell(q.x-.5f,q.y-h*.5f);
            var c=a.sqrMagnitude<b.sqrMagnitude?a:b;
            float d=.5f-Mathf.Max(Mathf.Abs(c.x),Mathf.Abs(c.x)*.5f+Mathf.Abs(c.y)*.866025f);
            float line=Mathf.Clamp01(1-d*22);
            float rim=Mathf.Pow(r,12);
            float glint=Mathf.Max(0,-p.y-p.x*.5f)*rim;
            var tint=Color.Lerp(new Color(.02f,.34f,.67f),new Color(.57f,1,1),line+.65f*rim+glint);
            tint.a=Mathf.Clamp01(.04f+.22f*r*r+line*(.24f+.56f*r)+.49f*rim+glint);
            return tint;
        });
        returnOrb=Effect(192,192,(x,y)=>{
            float r=new Vector2(x-95.5f,y-95.5f).magnitude/96;
            var color=Color.Lerp(Color.white,new Color(0,.86f,1),Mathf.Clamp01((r-.22f)*5));
            color.a=Mathf.Clamp01((1-r)*1.7f);
            return color;
        });
        dome.texture.filterMode=returnOrb.texture.filterMode=FilterMode.Trilinear;
    }

    void DrawShell(int i)
    {
        var shell=shells[i];
        shell.enabled=MirrorActive(i);
        if(!shell.enabled) return;
        float age=1.4f-s.mirror;
        shell.transform.position=bodies[i].position;
        shell.transform.localScale=Vector3.one*(3.01f+.05f*Mathf.Sin(age*13))*Mathf.SmoothStep(.73f,1,age*12);
        shell.transform.rotation=Quaternion.Euler(0,0,age*17);
        shell.color=new Color(1,1,1,Mathf.Clamp01(s.mirror*6));
    }

    // Use simulation progress for both host and guest, including the lethal hit.
    void DrawReturn(Threat t,Vector2 from,Vector2 to,Vector2 point,float progress,float hitAge)
    {
        bool impact=hitAge>=0;
        float pulse=impact?hitAge/.4f:progress*4;
        t.aim.enabled=pulse<1;
        if(t.aim.enabled) {
            t.aim.sprite=shock;
            t.aim.transform.position=impact?to:from;
            t.aim.transform.localScale=Vector3.one*(.55f+2.1f*pulse);
            t.aim.color=new Color(.53f,1,1,1-pulse);
        }
        t.shot.enabled=true;
        t.shot.sprite=returnOrb;
        t.shot.transform.position=point;
        t.shot.transform.localScale=Vector3.one*(impact?2.4f*(1-pulse):1.06f);
        t.shot.color=Color.white;
        for(int k=0;k<t.trail.Length;k++) {
            var frag=t.trail[k];
            frag.enabled=true;
            float v=(k+1f)/t.trail.Length;
            var dir=(to-from).normalized;
            float angle=k*2.4f;
            frag.transform.position=impact?to+new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*pulse*(1.1f+v):
                Vector2.Lerp(point,from,v*.72f);
            frag.sprite=impact?crystal:returnOrb;
            frag.color=impact?new Color(.6f,1,1,1-pulse):new Color(.48f,1,1,1-v*.7f);
            frag.transform.rotation=Quaternion.Euler(0,0,Mathf.Rad2Deg*(impact?angle:Mathf.Atan2(dir.y,dir.x)));
            frag.transform.localScale=impact?Vector3.one*.33f:new Vector3(.86f,.45f*(1-v*.8f),1);
        }
    }

    void MirrorPreview(float x,float foot,float size,float dir,float age)
    {
        float y=foot-size*.49f;
        var origin=new Vector2(x+dir*size*.96f,y-size*.67f);
        var contact=new Vector2(x+dir*size*.51f,y-size*.26f);
        float u=(age-1.05f)/.65f;
        var old=GUI.color;
        int frame=GuardFrame(age-.49f);
        StampFox(guardFrames[frame],x,foot,size,dir<0,new SkillMotion(0,2,frame,age-.49f));
        if(!enemies[0,0]) LoadMonsters();
        Stamp(enemies[2,u>=1?3:2],origin.x,origin.y,size*.42f,size*.42f);
        float width=size*(1.25f+.03f*Mathf.Sin(age*12));
        GUI.color=new Color(1,1,1,Mathf.Clamp01(Mathf.Min(age-.49f,1.89f-age)*6));
        Stamp(dome,x,y,width,width,age*18);
        GUI.color=old;
        if(u<0) {
            var p=Vector2.Lerp(origin,contact,(age-.18f)/.87f);
            Stamp(ember,p.x,p.y,size*.24f,size*.24f);
        } else {
            var p=Vector2.Lerp(contact,origin,u);
            float flash=u<1?u*3:(u-1)*1.6f;
            if(flash<1) {
                var at=u<1?contact:origin;
                GUI.color=new Color(.55f,1,1,1-flash);
                float ring=size*(.25f+.5f*flash);
                Stamp(shock,at.x,at.y,ring,ring);
            }
            GUI.color=old;
            if(u<1) for(int i=8;i>=0;i--) {
                var q=Vector2.Lerp(p,contact,i*.085f);
                float w=size*(.28f-.027f*i);
                Stamp(returnOrb,q.x,q.y,w,w);
            }
        }
        GUI.color=old;
    }
}
