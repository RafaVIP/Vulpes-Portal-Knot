using UnityEngine;

public partial class KnotGame
{
    // Bilinear samples inside each mip, with continuous transitions while zooming.
    static Sprite Effect(int w,int h,System.Func<int,int,Color> pixel)
    {
        var pixels=new Color32[w*h];
        for(int y=0;y<h;y++)
            for(int x=0;x<w;x++) pixels[(h-1-y)*w+x]=pixel(x,y);
        var tex=new Texture2D(w,h,TextureFormat.RGBA32,true) {
            filterMode=FilterMode.Trilinear,wrapMode=TextureWrapMode.Clamp,anisoLevel=2
        };
        tex.SetPixels32(pixels);
        tex.Apply(true,true);
        return Sprite.Create(tex,new Rect(0,0,w,h),Vector2.one*.5f,h,0,SpriteMeshType.FullRect);
    }

    Sprite jadeBlade,roseSpin,iceWake,prism,tonicFlask,bubble;
    SpriteRenderer iceTail,flask;
    readonly SpriteRenderer[] foam=new SpriteRenderer[9];
    readonly SpriteRenderer[,] heroMotes=new SpriteRenderer[2,12];

    static Color Ribbon(float distance,Color rim,Color inner)
    {
        float d=Mathf.Abs(distance);
        var c=Color.Lerp(Color.white,inner,Mathf.SmoothStep(0,1,d*1.6f));
        c=Color.Lerp(c,rim,Mathf.SmoothStep(0,1,(d-.55f)*1.9f));
        c.a=1-Mathf.SmoothStep(0,.66f,(d-.86f)*4)-.34f*Mathf.SmoothStep(0,1,(d-1)/1.35f);
        return c;
    }

    static Sprite Blade(int kind,Color edge,Color light)
    {
        return Effect(512,512,(x,y)=>{
            var p=new Vector2(x-255.5f,y-255.5f)/256;
            float r=p.magnitude;
            if(r>.995f || r<.32f) return Color.clear;
            float a=Mathf.Atan2(p.y,p.x);
            // The staff leaves two opposing sweeps. The sword has a shorter, heavier edge.
            if(kind==2) a=Mathf.Repeat(a+1.57f,Mathf.PI)-1.57f;
            float t=(a+1.55f)/(kind==0?3.85f:kind==1?2.84f:3.14f);
            if(t<=0 || t>=1) return Color.clear;
            float envelope=Mathf.Sin(t*Mathf.PI);
            float radius=.90f-(kind==2?.22f:.35f)*(1-t)*(1-t);
            float w=.001f+envelope*(.018f+t*(kind==1?.118f:.074f));
            float d=r-radius;
            float split=.09f+.025f*Mathf.Sin(8*a);
            float band=Mathf.Min(Mathf.Abs(d)/w,Mathf.Abs(d+split)/(w*.26f)+.27f);
            if(kind!=1) band=Mathf.Min(band,Mathf.Abs(d+.19f+.045f*Mathf.Cos(a*4))/(w*.19f)+.46f);
            var c=Ribbon(band,edge,light);
            c.a*=Mathf.Clamp01(envelope*8)*Mathf.Clamp01((.995f-r)*17);
            return c;
        });
    }

    void HeroArt()
    {
        crescent=Blade(0,Ink("8420F3"),Ink("FF98FA"));
        jadeBlade=Blade(1,Ink("13A571"),Ink("EBFF67"));
        roseSpin=Blade(2,Ink("EB1668"),Ink("FFD795"));
        prism=Effect(96,96,(x,y)=>{
            float u=Mathf.Abs(x-47.5f)/48,v=Mathf.Abs(y-47.5f)/48;
            float d=u+v;
            var c=Color.Lerp(Color.white,new Color(.43f,.86f,1),y<48?d*.3f:d);
            c.a=Mathf.Clamp01((1-d)*28);
            return c;
        });
        tonicFlask=Effect(96,96,(x,y)=>{
            float dx=Mathf.Abs(x-48);
            float r=new Vector2(x-48,y-60).magnitude;
            if(y<6 || (r>32 && (y>37 || dx>14))) return Color.clear;
            if(y<15) return Ink("E5A358");
            if(r>28 && (y>33 || dx>10) || (x-36)*(x-36)+(y-48)*(y-48)<24) return Color.white;
            return y<52+3*Mathf.Sin(x*.15f)?Ink("A0ECFF"):Color.Lerp(Ink("32FFFF"),Ink("354DD6"),(y-52)/40f);
        });
        bubble=Effect(48,48,(x,y)=>{
            float r=new Vector2(x-24,y-24).magnitude;
            if(r>22) return Color.clear;
            return r>18 || (x-16)*(x-16)+(y-15)*(y-15)<17?Ink("D5FFFF"):new Color(.22f,.75f,1,.29f);
        });
        iceWake=Effect(512,192,(x,y)=>{
            float u=x/512f,v=(y-95.5f)/96;
            float line=Mathf.Abs(v)-.45f*u;
            float d=Mathf.Min(Mathf.Abs(line)*14,Mathf.Abs(v)*4);
            d=Mathf.Min(d,Mathf.Abs(line+.19f*Mathf.Sin(u*8))*28+.36f);
            var c=Ribbon(d,new Color(.12f,.39f,1),new Color(.32f,1,1));
            c.a*=u*Mathf.Clamp01((1-u)*6);
            return c;
        });
    }

    void MakeHeroEffects()
    {
        iceTail=Shape("Estela glacial",default,1,1,"FFFFFF",6);
        iceTail.sprite=iceWake;
        flask=Shape("Tónico",default,.45f,.45f,"FFFFFF",10);
        flask.sprite=tonicFlask;
        for(int j=0;j<foam.Length;j++) {
            foam[j]=Shape("Burbuja",default,1,1,"FFFFFF",9);
            foam[j].sprite=bubble;
        }
        for(int i=0;i<party;i++)
            for(int j=0;j<12;j++) {
                var part=heroMotes[i,j]=Shape("Destello",default,1,1,"FFFFFF",j%3==0?8:4);
                part.sprite=prism;
            }
    }

    void DrawHeroEffects()
    {
        iceTail.enabled=s.iceLife>0;
        if(iceTail.enabled) {
            float len=Mathf.Min(2.45f,(HeroStats.IceLifetime-s.iceLife)*HeroStats.IceSpeed);
            iceTail.transform.position=s.icePos-s.iceDir*(len*.5f);
            iceTail.transform.rotation=Quaternion.Euler(0,0,Bearing(s.iceDir));
            iceTail.transform.localScale=new Vector3(len*192/512,.93f+.1f*Mathf.Sin(s.time*42),1);
        }
        int panda=Hero(0)==1?0:party==2 && Hero(1)==1?1:-1;
        bool active=panda>=0 && s.tonicLeft>0 && s.transition==0;
        flask.enabled=active;
        if(active) {
            float side=skins[panda].flipX?-1:1;
            float sip=Sip(3-s.tonicLeft);
            flask.transform.position=(Vector3)bodies[panda].position+new Vector3(side*.33f,.14f+.48f*sip,0);
            flask.transform.rotation=Quaternion.Euler(0,0,side*(14+56*sip+8*Mathf.Sin(s.time*8)));
        }
        for(int j=0;j<foam.Length;j++) {
            var b=foam[j]; b.enabled=active;
            if(!active) continue;
            float u=Mathf.Repeat(j*.38f+s.time*.9f,1);
            b.transform.position=bodies[panda].position+new Vector2(.8f*Mathf.Sin(j*7+u*2),u*2-.2f);
            b.transform.localScale=Vector3.one*(.16f*Mathf.Sin(u*Mathf.PI));
        }
        for(int i=0;i<party;i++) DrawMotes(i);
    }

    static float Sip(float age) => Mathf.SmoothStep(0,1,age/.34f)*Mathf.SmoothStep(1,0,(age-.34f)/.4f);

    void DrawMotes(int i)
    {
        int h=Hero(i);
        bool rage=h==1 && (s.WindingUp || s.Enraged(h));
        bool wings=h==2 && s.wingLeft>0 && s.wingOwner==i;
        bool dash=h==2 && s.flash[i]>0 && Mathf.Abs(s.velocity[i].x)>=HeroStats.DashSpeed-.1f;
        bool snow=h==2 && Blizzard;
        bool mirror=MirrorActive(i);
        bool spin=h==1 && s.arts[1].special && s.arts[1].left>0;
        bool link=h==0 && s.rayLife>0;
        Vector2 center=bodies[i].position;
        for(int j=0;j<12;j++) {
            var part=heroMotes[i,j];
            part.enabled=rage || wings || dash || snow || mirror || spin || link;
            if(!part.enabled) continue;
            float u=Mathf.Repeat(s.time*(dash?4:1.6f)+j*.618f,1);
            float a=j*2.4f+s.time*(spin?12:3);
            float side=j%2==0?1:-1;
            float length=.19f,width=.085f,angle=a*Mathf.Rad2Deg;
            Vector2 p;
            var color=new Color(.65f,1,1);
            if(link) {
                p=s.rayTo+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*(1-s.rayLife*6);
                color.a=s.rayLife*6;
            } else if(mirror || spin) {
                float r=mirror?1.48f:2.12f;
                p=center+new Vector2(r*Mathf.Cos(a),r*Mathf.Sin(a)*(spin?.39f:1));
                angle+=90;
                if(spin) { color=new Color(1,.44f,.68f); length=.64f; }
            } else if(rage) {
                p=center+new Vector2(side*(.62f+.25f*Mathf.Sin(a+u*4)),u*2.18f-.47f);
                angle=90+side*14;
                length=.29f+u*.24f;
                color=new Color(1,.19f+.65f*u,.12f);
            } else if(snow) {
                p=(Vector2)snowman.transform.position+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*(.52f+u*1.68f);
                angle+=72;
                length=.48f;
            } else if(dash) {
                p=center+new Vector2(-Mathf.Sign(s.velocity[i].x)*u*2.66f,.24f*Mathf.Sin(a)-.21f);
                angle=0; length=.94f;
            } else {
                float f=(j/2)/5f;
                float flap=Mathf.Sin(s.time*13)*.25f;
                p=center+new Vector2(side*(.66f+f*.88f),.1f+f*(.8f+flap));
                angle=90+side*(28+f*26);
                length=.74f-f*.38f; width=.19f;
            }
            color.a*=wings && !dash && !snow?Mathf.Clamp01(s.wingLeft*6):Mathf.Sin(u*Mathf.PI);
            part.color=color;
            part.transform.position=p;
            part.transform.rotation=Quaternion.Euler(0,0,angle);
            part.transform.localScale=new Vector3(length,width,1);
        }
    }
}
