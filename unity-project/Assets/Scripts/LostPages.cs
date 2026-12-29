using UnityEngine;

public partial class KnotGame
{
    bool Grove => s.arena && s.levelId==7;
    static int MotherLife(bool single) => single?16:26;
    int MemoryLife => MotherLife(solo);
    readonly Sprite[] mother=new Sprite[4];
    readonly SpriteRenderer[] bonds=new SpriteRenderer[36];
    SpriteRenderer reaper,slashRing;
    Sprite sickle,razorLeaf,lance;
    SpriteRenderer spear,ward,fractureSky;
    readonly SpriteRenderer[] groveTrees=new SpriteRenderer[2];
    const float FractureSeconds=3.2f;
    float FractureAge => s.weatherTime-s.foes[0].collapseAt;
    bool Fracturing => Grove && Full && FractureAge<FractureSeconds;
    static float MotherDuration(int move) => move switch {2=>.78f,3=>.85f,_=>1.45f};
    static float Reach(float u) => Mathf.SmoothStep(0,1,u*3)*Mathf.SmoothStep(1,0,(u-.57f)/.43f);
    static Vector2 LancePoint(Foe f,float u) =>
        f.pos+Vector2.up*.46f+f.emberA*(1.3f+2.05f*Reach(u));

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
            lance=Effect(768,128,(x,y)=>{
                float u=x/768f,v=(y-64)/64f,a=Mathf.Abs(v);
                if(u>.68f) {
                    float width=Mathf.Min((1-u)*2.8f,(u-.68f)*6);
                    if(a<width) return a>width-.065f || a<.045f?vein:v<0?edge:jade;
                }
                if(Mathf.Abs(u-.69f)*12+a<.56f) return a<.24f?edge:vein;
                if(a>.13f || u>.82f) return Color.clear;
                return a>.09f || Mathf.Repeat(u*26+v,1)<.17f?vein:jade;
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
            groveTrees[side<0?0:1]=grove.GetComponent<SpriteRenderer>();
            groveTrees[side<0?0:1].color=Ink("72CE96");
        }
        spear=Shape("Lanza de espino",default,1,1,"FFFFFF",8);
        spear.sprite=lance;
        ward=Shape("Pacto de raíces",default,4.6f,4.6f,"99FFB8",7);
        ward.sprite=shock;
        fractureSky=Shape("Fractura",default,1,1,"FFFFFF",-49);
        fractureSky.sprite=Horizon(7);
        fractureSky.enabled=ward.enabled=spear.enabled=false;
        gate=Shape("Página recuperada",new Vector2(exit,1.5f),2.6f,3,"FFFFFF",-3);
        gate.sprite=arch;
        announcedVictory=false;
    }

    static Vector2 LeafPath(Foe f,float u,int j)
    {
        float x=Mathf.Lerp(f.start.x,f.target.x,u);
        return new Vector2(x,.78f+.25f*Mathf.Sin(u*9+j)+j*1.45f);
    }

    void FightMemory(Foe f,float dt)
    {
        // Older checkpoints can already be below the threshold.
        if(f.wave==0 && f.hp<=f.sealLife) {
            f.wave=1; f.recoveryCap=f.sealLife;
            s.CallGuardians();
        }
        f.timer-=AttackClock(f,dt*1.16f);
        if(f.cycle==Strike) {
            float u=Mathf.Clamp01(1-f.timer/MotherDuration(f.attack));
            if(f.attack==1 || f.attack==3)
                f.pos=Vector2.Lerp(f.start,f.target,f.attack==3?u*(.45f+.55f*u):u);
            for(int i=0;i<party;i++) {
                if((f.hitMask&(1<<i))!=0) continue;
                var p=s.position[i];
                bool hit=f.attack switch {
                    0=>Vector2.Distance(p,LeafPath(f,u,0))<.72f ||
                       Vector2.Distance(p,LeafPath(f,u,1))<.64f ||
                       Vector2.Distance(p,LeafPath(f,u,2))<.64f,
                    2=>u<.68f && SegmentDistance(p,f.pos,LancePoint(f,u))<.61f,
                    _=>Vector2.Distance(p,f.pos)<1.15f
                };
                if(!hit) continue;
                f.hitMask|=1<<i;
                if(s.reflect>0) {
                    Wound(f,2,Hero(i));
                    if(f.cycle!=Strike || f.hp<=0) return;
                } else if(HitPlayer(i,1,f.attack==3?2:1)) {
                    int slot=i*4+Slots-1;
                    s.cooldown[slot]=Mathf.Max(3,s.cooldown[slot]);
                }
            }
            if(f.timer<=0) Enter(f,Recover,1.6f);
            return;
        }
        if(f.cycle==Warning && f.attack==3)
            f.pos=Vector2.Lerp(f.takeoff,f.start,Mathf.SmoothStep(0,1,(1.14f-f.timer)/.88f));
        if(f.timer>0) return;
        if(f.cycle==Warning) {
            f.hitMask=0; Enter(f,Strike,MotherDuration(f.attack)); Tone(.57f); return;
        }
        if(f.wave==1 && f.invocation>=4) { s.CallGuardians(); return; }
        int turn=f.invocation++;
        f.attack=f.wave==0?turn%3:(turn%4) switch {0=>3,1=>0,2=>1,_=>2};
        f.start=f.pos;
        var target=s.position[(turn+f.perchIndex)%party];
        float side=target.x<f.pos.x?-1:1;
        f.target=new Vector2(f.attack==0?side*10:Mathf.Clamp(target.x,-9,9),.85f);
        if(f.attack==2) {
            f.emberA=new Vector2(side,Mathf.Clamp((target.y-f.pos.y-.46f)/Mathf.Max(1,Mathf.Abs(target.x-f.pos.x)),-.55f,.65f)).normalized;
        }
        if(f.attack==3) {
            f.takeoff=f.pos;
            f.start=new Vector2(target.x+(target.x>0?-6:6),5.7f);
            f.target.x=Mathf.Clamp(target.x+(target.x>0?1:-1)*Mathf.Clamp((target.y-.85f)*1.6f,0,4),-9,9);
        }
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
        ward.enabled=show && f.Warded;
        ward.transform.position=t.body.transform.position;
        ward.transform.localScale=Vector3.one*(4.7f+.13f*Mathf.Sin(s.weatherTime*6));
        spear.enabled=show && (f.attack==2 || f.attack==3) && (attack || f.cycle==Warning);
        if(spear.enabled) {
            bool dive=f.attack==3;
            float u=attack?Mathf.Clamp01(1-f.timer/MotherDuration(f.attack)):0;
            Vector2 dir=dive?(f.target-f.start).normalized:f.emberA;
            t.body.flipX=dir.x>0;
            float wind=attack?0:Mathf.Clamp01(f.timer/1.14f);
            float tilt=(dir.x>0?1:-1)*wind*62;
            dir=Quaternion.Euler(0,0,tilt)*dir;
            var tip=dive?f.pos+dir*.75f:attack?LancePoint(f,u):f.pos+Vector2.up*.46f+dir*1.3f;
            spear.transform.position=tip-dir*1.8f;
            spear.transform.localScale=Vector3.one*.6f;
            spear.transform.rotation=Quaternion.Euler(0,0,Bearing(dir));
            t.body.transform.rotation=Quaternion.Euler(0,0,(dir.x>0?-1:1)*(dive?26:17*Reach(u)));
        }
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
            int j=i%3;
            leaf.sprite=i<3?razorLeaf:petal;
            leaf.sortingOrder=i<3?7:4;
            leaf.transform.position=LeafPath(f,Mathf.Max(0,i<3?u:u-i*.008f),j);
            leaf.transform.localScale=Vector3.one*(i<3?1.16f:.45f-i*.032f);
            float heading=f.target.x>f.start.x?0:180;
            leaf.transform.rotation=Quaternion.Euler(0,0,heading+(i<3?24*Mathf.Cos(u*9+j):340*s.weatherTime+i*27));
            leaf.color=i<3?Color.white:new Color(.35f,1,.71f,1-i*.09f);
        }
    }

    void DrawFracture()
    {
        var boss=s.foes[0];
        if(boss.hp>0) return;
        float u=Mathf.Clamp01(FractureAge/FractureSeconds);
        float blend=Mathf.SmoothStep(0,1,u);
        Color pink=Ink(palettes[7]);
        fractureSky.enabled=true;
        fractureSky.transform.position=sky.transform.position;
        fractureSky.transform.localScale=Vector3.one*Mathf.Max(sky.transform.localScale.x,
            (view.orthographicSize*view.aspect*2+3)/fractureSky.sprite.bounds.size.x);
        fractureSky.color=new Color(1,1,1,blend);
        foreach(var tree in groveTrees) tree.color=Color.Lerp(Ink("72CE96"),pink,blend);
        for(int i=0;i<surfaces.Count;i++)
            surfaces[i].tile.color=Color.Lerp(i==0?Ink("8BE5B5"):Color.white,pink,blend);
        foreach(var ray in sunbeams) {
            var c=Color.Lerp(Ink(palettes[6]),pink,blend);
            c.a=ray.color.a+.14f*Mathf.Sin(u*Mathf.PI);
            ray.color=c;
        }
        for(int i=0;i<motes.Length;i++) {
            var dust=motes[i];
            if(i<motes.Length*blend) dust.sprite=prism;
            dust.color=Color.Lerp(Ink(palettes[6]),pink,blend);
        }
        // A wave of shards breaks away from the fallen pillar.
        for(int i=0;i<bonds.Length;i++) {
            var shard=bonds[i];
            shard.enabled=u<1;
            if(!shard.enabled) continue;
            shard.sprite=prism;
            float a=i*2.4f+u*.6f;
            shard.transform.position=boss.pos+Vector2.up+new Vector2(Mathf.Cos(a),.64f*Mathf.Sin(a))*(.2f+u*(10+i%9));
            shard.transform.rotation=Quaternion.Euler(0,0,i*73+360*u);
            shard.transform.localScale=Vector3.one*((.32f+i%5*.12f)*(1-u));
            shard.color=Color.Lerp(Color.white,pink,u);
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
        if(Grove && f.hp<=0) { DrawFracture(); return; }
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
            bool corruption=(Cathedral || Grove) && f.Warded && s.foes[j+1].hp>0;
            Vector2 a=Grove?f.pos+Vector2.up:corruption?(Vector2)rigRoot.position+Vector2.up*2:f.pos;
            Vector2 b=corruption?s.foes[j+1].pos:a;
            Vector2 prev=a;
            for(int k=0;k<18;k++) {
                var part=bonds[j*18+k];
                part.enabled=corruption;
                if(!part.enabled) continue;
                float u=(k+1)/18f;
                var q=Vector2.Lerp(a,b,u)+Vector2.up*(Mathf.Sin(u*Mathf.PI)*(.32f*Mathf.Sin(u*9-t*7)));
                ThreadSegment(part,prev,q,.065f,Ink(Grove?"8AFFB1":"FF1644"));
                prev=q;
            }
        }
    }

    public static float DiveBank(float horizontal,float progress) =>
        -Mathf.Sign(horizontal)*14*Mathf.Sin(Mathf.PI*Mathf.Clamp01(progress));
}
