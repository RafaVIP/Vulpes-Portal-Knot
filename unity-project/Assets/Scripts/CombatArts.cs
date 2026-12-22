using UnityEngine;
using System;

[Serializable]
public sealed class CombatArt
{
    public float left;
    public bool special;
    public int hit,owner;
    public Vector2 dir,origin;
    public static CombatArt[] Empty()=>new[]{new CombatArt(),new CombatArt(),new CombatArt()};
}

public partial class KnotGame
{
    readonly Sprite[,] strikes=new Sprite[3,4];
    readonly SpriteRenderer[] slash=new SpriteRenderer[2];
    SpriteRenderer laser,aperture,iceBlock,snowman;
    Sprite crescent;
    SpriteRenderer flare;
    readonly Sprite[] lightRays=new Sprite[4];
    Texture2D spells,frost;
    static readonly float[] specialTime={BeamDuration,2.12f,1f};
    const float Swing=.46f;
    bool Blizzard=>s.arts[2].special && s.arts[2].left>0;
    Sprite snowMascot;
    Sprite MakeSnowMascot()
    {
        Color edge=Ink("172040"),ice=Ink("94E7FF"),scarf=Ink("EF477C"),blue=Ink("5465D7");
        var sprite=Paint(192,192,(x,y)=>{
            float dx=x-96,side=Mathf.Abs(dx);
            float head=dx*dx+(y-70)*(y-70);
            float body=dx*dx+(y-136)*(y-136)*1.44f;
            // Knit cap and pompom.
            if((dx+12)*(dx+12)+(y-11)*(y-11)<100) return Color.white;
            if(y<36 && head<60*60) return y>25?ice:blue;
            if(head<56*56) {
                if(head>52*52) return edge;
                if((side-17)*(side-17)+(y-57)*(y-57)<48) return edge;
                if(side>28 && side<41 && Mathf.Abs(y-69)<4) return Ink("FFAAC7");
                // Sideways V grin, inset into the white face.
                if(dx>=-18 && dx<=32 && Mathf.Abs(y-87)<(dx+18)*.36f)
                    return y>93 && dx>9?scarf:edge;
                return head>46*46 && y>85?ice:Color.white;
            }
            if(side<59 && y>105 && y<130 || dx>24 && dx<43 && y>=130 && y<155)
                return y<115?Ink("FF97AE"):scarf;
            if(body<62*62) {
                if(body>57*57 || side*side+Mathf.Pow(Mathf.Abs(y-151)-10,2)<31) return edge;
                return Color.Lerp(Color.white,ice,body/3600);
            }
            if(side<91 && side>45 && Mathf.Abs(y+side-192)<6) return edge;
            return Color.clear;
        });
        sprite.texture.filterMode=FilterMode.Bilinear;
        return sprite;
    }
    void InitCombatArt()
    {
        for(int h=0;h<3;h++) {
            var t=Resources.Load<Texture2D>("Cast"+h);
            for(int j=0;j<4;j++) strikes[h,j]=Sprite.Create(t,new Rect(j%2*256,(1-j/2)*256,256,256),
                new Vector2(.5f,0),256,0,SpriteMeshType.FullRect);
        }
        LoadBeam();
        snowMascot=MakeSnowMascot();
        spells=Resources.Load<Texture2D>("Spells");
        for(int frame=0;frame<4;frame++) {
            lightRays[frame]=Paint(512,64,(x,y)=>{
                float d=Mathf.Abs(y-31.5f);
                float pulse=Mathf.Cos(x*.067f-frame*Mathf.PI/2);
                float strand=Mathf.Abs(d-14-3*pulse);
                if(d<4+pulse) return Color.white;
                if(d<6+pulse) return new Color(.42f,1,1);
                if(strand<1.1f) return new Color(.67f,.96f,1,.95f);
                return new Color(.08f,.55f,1,Mathf.Pow(Mathf.Clamp01((31-d)/25),1.7f));
            });
        }
        crescent=Paint(160,160,(x,y)=>{
            var p=new Vector2(x-80,y-80);
            float r=p.magnitude,a=Mathf.Atan2(p.y,p.x);
            float edge=72+3*Mathf.Cos(3*a);
            float thickness=16*Mathf.Clamp01(1-Mathf.Abs(a)/2.3f);
            if(r>edge || r<edge-thickness) return Color.clear;
            return new Color(1,1,1,Mathf.Clamp01(1-(edge-r)/16));
        });
        frost=Paint(384,240,(x,y)=>{
            float dx=Mathf.Abs(x-192)/192f,dy=Mathf.Abs(y-120)/120f;
            float edge=Mathf.Max(dx,dy);
            float facet=Mathf.PerlinNoise(x*.096f,y*.096f);
            float opacity=.13f+Mathf.SmoothStep(0,.94f,(edge+facet*.25f-.81f)*3);
            return new Color(.25f+facet*.72f,.74f+facet*.26f,1,opacity);
        }).texture;
    }
    void MakeCombatArt()
    {
        for(int h=0;h<2;h++) {
            slash[h]=Shape("Barrido",default,1,1,h==0?"DF8DFF":"C8FF7D",8);
            slash[h].sprite=crescent;
        }
        MakeBeam();
        aperture=Shape("Umbral solar",default,1.55f,2.25f,"74F2FF",7);
        aperture.sprite=arch; Vortex(aperture);
        laser=Shape("Láser dimensional",default,1,1,"FFFFFF",8);
        flare=Shape("Fulgor solar",default,1,1,"FFDDFA",9);
        flare.sprite=halo;
        iceBlock=Shape("Bloque glacial",default,.98f,.98f,"FFFFFF",8);
        snowman=Shape("Muñeco de nieve",default,1.18f,1.18f,"FFFFFF",7);
        iceBlock.sprite=Sprite.Create(spells,new Rect(384,192,192,192),Vector2.one*.5f,192);
        snowman.sprite=snowMascot;
    }
    void CastArt(int i,int hero,bool special,Vector2 direction)
    {
        var a=s.arts[hero];
        a.owner=i; a.special=special; a.hit=0;
        a.left=special?specialTime[hero]:Swing;
        a.origin=bodies[i].position+Vector2.up*.21f;
        // The sword and staff face horizontally. Ranged attacks follow the aim stick.
        float sign=Mathf.Abs(direction.x)>.12f?Mathf.Sign(direction.x):facing[i];
        a.dir=hero==1 || special && hero==2?Vector2.right*sign:direction;
        if(hero==2 && !special) {
            s.iceLife=0;
            s.cooldown[i*4]=.65f;
        }
        s.flash[i]=special && hero==1?specialTime[1]:.14f;
        if(hero==2 && special) Tone(2.1f);
    }
    void CombatStep(float dt)
    {
        for(int h=0;h<3;h++) {
            var a=s.arts[h];
            if(a.left<=0) continue;
            float age=(a.special?specialTime[h]:Swing)-a.left;
            a.left=Mathf.Max(0,a.left-dt);
            if(a.left<.0001f) a.left=0;
            if(h==2) {
                if(!a.special && age<.19f && age+dt>=.19f) {
                    s.icePos=bodies[a.owner].position+Vector2.up*.24f;
                    s.iceDir=a.dir; s.iceLife=HeroStats.IceLifetime; Tone(1.58f);
                }
                continue;
            }
            bool beam=h==0 && a.special,spin=h==1 && a.special;
            if(beam && Hero(a.owner)!=0) { a.left=0; continue; }
            if(age<(spin?.5f:beam?Release:.085f)) continue;
            if(beam) {
                a.origin=HandWorld(bodies[a.owner].position,age,a.dir.x<0?-1:1);
                if(age<Release+dt) Tone(1.92f);
            } else a.origin=bodies[a.owner].position+Vector2.up*.2f;
            for(int j=0;j<pack.Length;j++) {
                var f=s.foes[j];
                if(f.hp<=0 || (a.hit&(1<<j))!=0) continue;
                var delta=f.pos-a.origin;
                bool hit=beam?SegmentDistance(f.pos,a.origin,a.origin+a.dir*(12*BeamGrowth(age)))<.84f:
                    spin?delta.magnitude<2.38f:delta.magnitude<HeroStats.For(h).reach &&
                    (h==0 || Vector2.Dot(a.dir,delta)>-.12f);
                if(!hit) continue;
                a.hit|=1<<j;
                Wound(f,s.AttackDamage(h,a.special?2:HeroStats.For(h).damage),h);
            }
        }
        if(s.iceLife<=0 || Blizzard) return;
        var old=s.icePos;
        s.icePos+=s.iceDir*(HeroStats.IceSpeed*Mathf.Min(dt,s.iceLife));
        s.iceLife-=dt;
        for(int j=0;j<pack.Length;j++) {
            var f=s.foes[j];
            if(f.hp<=0 || SegmentDistance(f.pos,old,s.icePos)>.83f) continue;
            Wound(f,HeroStats.For(2).damage,2); s.iceLife=0; Tone(.76f); break;
        }
    }
    static int CombatPose(int h,bool special,float age)
    {
        if(h==0) return Mathf.Min(3,(int)(age*4/Swing));
        if(h==1) return special?(age<.5f?2:3):age<.15f?0:1;
        return special?3:age<.09f?0:age<.19f?1:2;
    }
    void DrawCombatArt()
    {
        foreach(var spark in sparks) spark.enabled=false;
        core.enabled=flare.enabled=aperture.enabled=laser.enabled=snowman.enabled=slash[0].enabled=slash[1].enabled=false;
        iceBlock.enabled=s.iceLife>0;
        iceBlock.transform.position=s.icePos;
        iceBlock.transform.rotation=Quaternion.Euler(0,0,s.iceLife*360);
        for(int h=0;h<3;h++) {
            var a=s.arts[h];
            if(a.left<=0) continue;
            float age=(a.special?specialTime[h]:Swing)-a.left;
            bool beam=h==0 && a.special,spin=h==1 && a.special;
            float angle=Mathf.Atan2(a.dir.y,a.dir.x)*Mathf.Rad2Deg;
            if(beam) {
                if(Hero(a.owner)==0) DrawBeam(a,age);
                continue;
            }
            if(Blizzard && h==2) {
                float u=Mathf.Clamp01(age/.28f);
                snowman.enabled=true;
                snowman.transform.position=a.origin+a.dir*(1.35f*u)+Vector2.up*(3.6f*u*(1-u)-.14f);
                snowman.transform.rotation=Quaternion.Euler(0,0,360*u);
            }
            if(Hero(a.owner)!=h) continue;
            var skin=skins[a.owner];
            var tr=skin.transform;
            if(!beam) {
                int pose=CombatPose(h,a.special,age);
                skin.sprite=strikes[h,pose];
                skin.flipX=a.dir.x<0;
                tr.localPosition=Vector3.down*.51f;
                tr.localScale=Vector3.one*(h==1 && pose==1?2.45f:2.04f);
                if(spin && age>.5f) {
                    float turn=(age-.5f)*20;
                    skin.flipX=Mathf.Cos(turn)<0;
                    tr.localScale=new Vector3(2.04f*(.44f+.56f*Mathf.Abs(Mathf.Cos(turn))),2.04f,1);
                }
            }
            if(h>1 || beam || age<(spin?.5f:.085f)) continue;
            var arc=slash[h]; arc.enabled=true;
            arc.color=Ink(spin?"FFB5E5":h==0?"E695FF":"C8FF7D");
            arc.transform.position=a.origin;
            arc.transform.localScale=spin?new Vector3(5.1f,2.1f,1):Vector3.one*4.3f;
            arc.transform.rotation=Quaternion.Euler(0,0,spin?Mathf.Sin(age*16)*14:
                h==0?age*960:angle+(80-age*330)*a.dir.x);
            if(spin) arc.flipX=Mathf.Cos(age*20)<0;
            else arc.flipX=false;
        }
    }
    void SnowOverlay()
    {
        if(!Blizzard) return;
        float left=s.arts[2].left;
        float power=Mathf.Clamp01(Mathf.Min(1-left,left)*7);
        GUI.color=new Color(1,1,1,power);
        GUI.DrawTexture(new Rect(0,0,uiWidth,uiHeight),frost);
        for(int j=0;j<65;j++) {
            float x=Mathf.Repeat(j*139+Mathf.Sin(j+left*5)*21,uiWidth);
            float y=Mathf.Repeat(j*57-left*145,uiHeight);
            Jewel(x,y,2+j%5,"DAFFFF");
        }
        GUI.color=Color.white;
        Box(new Rect(uiWidth/2-101,77,202,32),InkBlue,.9f,14);
        TextAt(new Rect(uiWidth/2-100,77,200,32),$"CONGELACIÓN   {left:0.0} s",14,"A6F5FF",true);
    }
}
