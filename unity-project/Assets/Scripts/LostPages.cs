using UnityEngine;

public partial class KnotGame
{
    bool Grove => s.arena && s.levelId==7;
    static int MotherLife(bool single) => single?16:26;
    int MemoryLife => MotherLife(solo);
    readonly Sprite[] mother=new Sprite[4];
    readonly SpriteRenderer[] bonds=new SpriteRenderer[36];
    SpriteRenderer reaper,slashRing;
    Sprite sickle,razorLeaf;

    void LoadMotherArt()
    {
        if(!mother[0]) {
            var jade=Ink("08816F"); var edge=Ink("ADFFCB"); var vein=Ink("FFF2AC");
            razorLeaf=Effect(256,256,(x,y)=>{
                float u=(x+.5f)/256, mid=.43f+.16f*u-.14f*Mathf.Sin(Mathf.PI*u);
                float v=(y+.5f)/256-mid;
                float w=Mathf.Sin(u*Mathf.PI)*(.31f-.15f*u);
                float rib=Mathf.Repeat(u-Mathf.Abs(v)*.86f,.14f);
                float r=Mathf.Abs(v)/(w+.001f);
                if(r>1) return Color.clear;
                float shine=Mathf.Abs(v)<.012f || rib<.012f && r<.85f?1:0;
                var c=Color.Lerp(jade,edge,Mathf.Clamp01(r*r+(v<0?.26f:0)));
                return Color.Lerp(c,vein,shine*(1-r));
            });
            var atlas=Resources.Load<Texture2D>("Memory");
            var cells=new[]{new Rect(40,613,525,641),new Rect(567,600,687,654),
                new Rect(0,0,663,601),new Rect(664,0,590,573)};
            for(int i=0;i<4;i++) mother[i]=Sprite.Create(atlas,cells[i],Vector2.one*.5f,cells[i].height,0,SpriteMeshType.FullRect);
        }
    }
    void PlaceGrove()
    {
        exit=8.45f; finishHeight=0;
        LoadMotherArt();
        Rock(0,0,BridgeWidth);
        surfaces[0].tile.color=Ink("8BE5B5");
        for(int side=-1;side<=1;side+=2) {
            Rock(4.5f*side,1.65f,3);
            var wall=Shape("Raíces",new Vector2(side*10.5f,5),.4f,13,"FFFFFF");
            wall.enabled=false;
            wall.gameObject.AddComponent<BoxCollider2D>();
            var grove=Decorate("Memoria",new Vector2(side*8.8f,-.2f),8.6f,tree,-6);
            grove.GetComponent<SpriteRenderer>().color=Ink("72CE96");
        }
        gate=Shape("Página recuperada",new Vector2(exit,1.5f),2.6f,3,"FFFFFF",-3);
        gate.sprite=arch;
        announcedVictory=false;
    }

    static Vector2 LeafPath(Foe f,float u,int j)
    {
        float x=Mathf.Lerp(f.start.x,f.target.x,u);
        return new Vector2(x,.78f+.25f*Mathf.Sin(u*9+j)+j*1.7f);
    }

    void FightMemory(Foe f,float dt)
    {
        f.timer-=AttackClock(f,dt*1.16f);
        if(f.cycle==Strike) {
            float u=Mathf.Clamp01(1-f.timer/1.45f);
            if(f.attack==1) f.pos=Vector2.Lerp(f.start,f.target,u);
            for(int i=0;i<party;i++) {
                if((f.hitMask&(1<<i))!=0) continue;
                var p=s.position[i];
                bool hit=f.attack==1?Vector2.Distance(p,f.pos)<1.15f:
                    Vector2.Distance(p,LeafPath(f,u,0))<.78f || Vector2.Distance(p,LeafPath(f,u,1))<.64f;
                if(!hit) continue;
                f.hitMask|=1<<i;
                if(s.reflect>0) Wound(f,2,Hero(i));
                else if(HitPlayer(i,1)) {
                    int slot=i*4+Slots-1;
                    s.cooldown[slot]=Mathf.Max(3,s.cooldown[slot]);
                }
            }
            if(f.timer<=0) Enter(f,Recover,1.6f);
            return;
        }
        if(f.timer>0) return;
        if(f.cycle==Warning) {
            f.hitMask=0; Enter(f,Strike,1.45f); Tone(.57f); return;
        }
        f.attack=f.invocation++%2;
        f.start=f.pos;
        var target=s.position[f.invocation%party];
        f.target=new Vector2(f.attack==0?Mathf.Sign(target.x-f.pos.x)*10:Mathf.Clamp(target.x,-8,8),.85f);
        Enter(f,Warning,1.14f);
    }
    void DrawMemory(Threat t,Foe f)
    {
        bool show=f.hp>0;
        bool attack=show && f.cycle==Strike;
        bool veil=show && f.attack==1 && (f.cycle==Warning || attack);
        int pose=f.cycle==Warning?1:attack?2:f.cycle==Recover?3:0;
        t.body.enabled=show;
        t.body.sprite=mother[pose];
        if(Mathf.Abs(f.target.x-f.pos.x)>.05f) t.body.flipX=f.target.x>f.pos.x;
        t.body.transform.position=f.pos+Vector2.up*(1.01f+.07f*Mathf.Sin(s.weatherTime*3));
        float dt=paused || Blizzard || f.Stunned(s.time)?0:Time.deltaTime;
        t.thrust=Mathf.Lerp(t.thrust,attack?1:0,1-Mathf.Exp(-13*dt));
        t.charge=Mathf.Lerp(t.charge,f.cycle==Warning?1:0,1-Mathf.Exp(-9*dt));
        float breath=.035f*Mathf.Sin(s.weatherTime*3-.65f);
        t.body.transform.localScale=new Vector3(3.85f-breath+.09f*t.charge,3.85f+breath-.11f*t.charge,1);
        t.body.transform.rotation=Quaternion.Euler(0,0,(t.body.flipX?-1:1)*(5*t.thrust-3*t.charge));
        for(int i=1;i<3;i++) {
            var island=surfaces[i];
            bool gone=veil && i==(f.target.x<0?1:2);
            island.tile.color=gone?new Color(.6f,1,1,attack?.08f:.4f):Color.white;
            island.solid.enabled=!(gone && attack);
        }
        for(int i=0;i<t.trail.Length;i++) {
            var leaf=t.trail[i]; leaf.enabled=attack && f.attack==0;
            if(!leaf.enabled) continue;
            float u=Mathf.Clamp01(1-f.timer/1.45f);
            int j=i%2;
            leaf.sprite=i<2?razorLeaf:petal;
            leaf.sortingOrder=i<2?7:4;
            leaf.transform.position=LeafPath(f,Mathf.Max(0,u-i*.008f),j);
            leaf.transform.localScale=Vector3.one*(i<2?1.16f:.45f-i*.032f);
            float heading=f.target.x>f.start.x?0:180;
            leaf.transform.rotation=Quaternion.Euler(0,0,heading+(i<2?24*Mathf.Cos(u*9+j):340*s.weatherTime+i*27));
            leaf.color=i<2?Color.white:new Color(.35f,1,.71f,1-i*.09f);
        }
    }

    void MakeBossThreads()
    {
        if(!s.arena) return;
        for(int i=0;i<bonds.Length;i++)
            bonds[i]=Shape("Costura",default,1,.045f,"FF3559",3);
        if(!Cathedral) return;
        if(!sickle) sickle=ForgeScythe();
        reaper=Shape("Guadaña de Messifer",default,5.8f,5.8f,"FFFFFF",10);
        reaper.sprite=sickle;
        slashRing=Shape("Filo",default,5,5,"FF70AC",9);
    }
    Sprite ForgeScythe()
    {
        var dark=Ink("260F2B"); var wine=Ink("A02050"); var rose=Ink("FF5690");
        var brass=Ink("AC623D"); var gold=Ink("FFDE9C");
        return Effect(768,768,(x,y)=>{
            float u=(x-383.5f)/384,v=(y-383.5f)/384;
            float boss=Mathf.Abs(u-.74f)+Mathf.Abs(v)*.84f;
            if(boss<.117f) {
                if(boss<.06f) return Color.Lerp(Color.white,rose,boss/.06f);
                return boss<.077f?dark:Color.Lerp(gold,brass,boss/.117f);
            }
            float shaft=Mathf.Abs(v);
            if(shaft<.026f && u>-.89f && u<.75f) {
                bool band=Mathf.Abs(u)>.81f || Mathf.Abs(u)>.32f && Mathf.Repeat(u,.14f)<.025f;
                return band || shaft>.019f?Color.Lerp(gold,brass,shaft/.026f):Color.Lerp(wine,dark,shaft/.019f);
            }
            float t=(v+.07f)/.94f;
            if(t<0 || t>=1) return Color.clear;
            float outer=.86f-.1f*t-.65f*t*t*t;
            float width=(.25f+.06f*Mathf.Sin(5*t))*(1-t);
            float d=(outer-u)/width;
            if(d<0 || d>1) return Color.clear;
            if(d<.085f) return gold;
            if(d>.81f) return Color.Lerp(rose,Color.white,(d-.81f)/.19f);
            float facets=.5f+.5f*Mathf.Cos(24*t+4*d);
            return Color.Lerp(dark,rose,.12f+.55f*d+.24f*facets);
        });
    }
    void DrawBossThreads()
    {
        if(!s.arena) return;
        var f=s.foes[0];
        float t=s.weatherTime;
        if(Cathedral) {
            bool spin=f.hp>0 && f.attack==Swoop && f.cycle==Strike && !f.Stunned(s.time);
            reaper.enabled=slashRing.enabled=spin;
            if(spin) {
                float u=RitualAge(f);
                var centre=f.pos+Vector2.up*.36f;
                var rot=Quaternion.Euler(0,0,Mathf.Sign(f.target.x-f.start.x)*(-720*u));
                reaper.transform.position=slashRing.transform.position=centre;
                reaper.transform.rotation=slashRing.transform.rotation=rot;
                slashRing.sprite=hostileArt[(int)Species.Bat,EnergyFrame];
                // The scythe spins around the hit volume while the body banks into the dive.
                rigRoot.RotateAround(centre,Vector3.forward,DiveBank(f.target.x-f.start.x,u));
            }
        }
        for(int j=0;j<2;j++) {
            bool corruption=Cathedral && f.Warded && s.foes[j+1].hp>0;
            Vector2 a=corruption?(Vector2)rigRoot.position+Vector2.up*2:f.pos;
            Vector2 b=corruption?s.foes[j+1].pos:a;
            Vector2 prev=a;
            for(int k=0;k<18;k++) {
                var part=bonds[j*18+k];
                part.enabled=corruption;
                if(!part.enabled) continue;
                float u=(k+1)/18f;
                var q=Vector2.Lerp(a,b,u)+Vector2.up*(Mathf.Sin(u*Mathf.PI)*(.32f*Mathf.Sin(u*9-t*7)));
                ThreadSegment(part,prev,q,.065f,Ink("FF1644"));
                prev=q;
            }
        }
    }

    public static float DiveBank(float horizontal,float progress) =>
        -Mathf.Sign(horizontal)*14*Mathf.Sin(Mathf.PI*Mathf.Clamp01(progress));
}
