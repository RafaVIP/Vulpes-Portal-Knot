using UnityEngine;

public partial class KnotGame
{
    Transform rigRoot;
    Material cloth,chapel;
    readonly SpriteRenderer[] limbs=new SpriteRenderer[6],ritualSparks=new SpriteRenderer[2],handFire=new SpriteRenderer[2];
    readonly Sprite[,] rigArt=new Sprite[2,4];
    readonly SpriteRenderer[] sealFlames=new SpriteRenderer[18],plumes=new SpriteRenderer[7];
    SpriteRenderer sealAura;
    float lift,reach,bend,turn,guard,wrist,elbow;
    int rigSide;

    void LoadRigArt(bool m)
    {
        int id=m?1:0;
        if(!cloth) cloth=new Material(Resources.Load<Shader>("BossSilk"));
        if(!rigArt[id,0]) {
            var tex=Resources.Load<Texture2D>(m?"DemonRig":"PlagueRig");
            Sprite Piece(int x,int y,int w,int h,int px,int py) =>
                Sprite.Create(tex,new Rect(x,1254-y-h,w,h),new Vector2((px-x)/(float)w,1-(py-y)/(float)h),1254,0,SpriteMeshType.FullRect);
            rigArt[id,0]=m?Piece(0,0,869,1254,373,1248):Piece(0,0,672,1254,307,1240);
            rigArt[id,1]=m?Piece(917,55,171,359,999,152):Piece(873,74,183,342,955,175);
            rigArt[id,2]=m?Piece(927,442,180,420,1048,485):Piece(832,474,201,384,974,510);
            rigArt[id,3]=m?Piece(800,868,445,365,834,914):Piece(674,892,567,300,984,981);
        }
    }

    void RigBoss(Threat t)
    {
        bool m=Cathedral;
        int id=m?1:0;
        LoadRigArt(m);
        rigRoot=t.body.transform;
        t.body.enabled=false;
        lift=reach=bend=guard=wrist=elbow=0; turn=rigSide=1;
        SpriteRenderer Part(int k,int art,int layer,Transform parent) {
            var p=limbs[k]=Shape("Articulación",default,1,1,"FFFFFF",layer);
            p.sprite=rigArt[id,art];
            p.transform.SetParent(parent,false);
            return p;
        }
        Part(0,0,5,rigRoot).sharedMaterial=cloth;
        for(int j=0;j<2;j++) {
            var upper=Part(1+j,1,j==0?4:6,rigRoot);
            upper.transform.localScale=Vector3.one*(m?.69f:.72f);
            var fore=Part(3+j,2,j==0?4:7,upper.transform);
            fore.transform.localPosition=new Vector2(m?.021f:-.006f,-.157f);
            var light=handFire[j]=Shape("Conjuro",default,1,1,m?"FF629C":"B8FF27",9);
            light.sprite=halo;
            light.transform.SetParent(fore.transform,false);
            light.transform.localPosition=new Vector2(-.037f,-.199f);
            var core=ritualSparks[j]=Shape("Núcleo de conjuro",default,1,1,"FFFFFF",10);
            core.transform.SetParent(light.transform,false);
        }
        Part(5,3,m?6:8,m?rigRoot:limbs[3].transform);
        if(m) SetFlightArt();
        cloth.SetFloat("_Demon",id);
    }

    void PoseBoss(Foe f,Color tint,bool preparing,bool active,float u)
    {
        bool m=f.mesifer, casting=f.Warded || preparing;
        bool thrust=m?f.attack==Swoop:f.attack!=PlagueWave;
        float time=s.weatherTime;
        float dt=paused || Blizzard?0:Mathf.Min(Time.deltaTime,.1f);
        float Ease(float a,float b,float speed) => Mathf.Lerp(a,b,1-Mathf.Exp(-dt*speed));
        float recoil=active?1-Mathf.SmoothStep(0,1,u):0;
        float breathing=Mathf.Sin(time*3.2f);
        bool low=f.cycle==Recover || f.Stunned(s.time) || f.hp==0;
        lift=Ease(lift,casting?1:0,casting?5:12);
        reach=Ease(reach,active?(thrust?1:.75f)*(.45f+.55f*recoil):0,active?17:6);
        bend=Ease(bend,low?1:preparing?.32f:0,6);
        guard=Ease(guard,f.Warded?1:0,7);
        elbow=Ease(elbow,lift,14);
        wrist=Ease(wrist,reach,active?24:11);
        float look=preparing || active?f.target.x-f.start.x:s.position[0].x-f.pos.x;
        if(m) {
            bool flying=f.cycle==Airborne || f.cycle==Descending || f.Warded;
            airLift=Ease(airLift,flying?1:0,6);
            wingPhase+=dt*(3.1f+6.7f*airLift);
            if(flying) look=f.Warded?s.position[0].x-f.pos.x:f.target.x-f.pos.x;
        }
        if(!m) look=f.target.x-f.pos.x;
        if(Mathf.Abs(look)>.39f) rigSide=look>0?-1:1;
        turn=Ease(turn,rigSide,12);
        float height=m?4.82f:3.82f;
        float lean=bend*10+reach*(thrust?16:6)-lift*5+breathing*1.4f;
        rigRoot.position=new Vector2(f.pos.x,(m?0:f.pos.y-.85f)+.035f*breathing);
        rigRoot.localScale=new Vector3(height*Mathf.Sign(turn)*(.63f+.37f*Mathf.Abs(turn)),height*(1-.13f*bend+.012f*breathing),1);
        rigRoot.rotation=Quaternion.Euler(0,0,turn*lean);
        cloth.SetFloat("_Clock",time);
        cloth.SetFloat("_Power",lift+reach+(m?airLift:0));
        cloth.SetFloat("_Bend",bend);
        foreach(var piece in limbs) piece.color=tint;
        for(int j=0;j<2;j++) {
            float side=j==0?-1:1;
            float fan=side*(17+5*Mathf.Sin(time*2.5f+j)+lift*94);
            float angle=Mathf.Lerp(fan,thrust?-81+side*15:side*88,reach);
            var upper=limbs[j+1].transform;
            upper.localPosition=new Vector2(side*.055f,m?.625f:.656f-.057f*bend);
            upper.localRotation=Quaternion.Euler(0,0,angle);
            var fore=limbs[j+3].transform;
            fore.localRotation=Quaternion.Euler(0,0,side*(18+elbow*32+4*Mathf.Sin(time*3.2f-.55f))-12*(1-wrist));
            float size=(lift+.7f*reach)*((m?.44f:.38f)+.06f*Mathf.Sin(time*20+j));
            handFire[j].transform.localScale=Vector3.one*size;
            handFire[j].enabled=f.hp>0;
            ritualSparks[j].enabled=f.hp>0 && size>.02f;
            if(m) {
                var fire=ritualSparks[j];
                fire.sprite=square;
                fire.sharedMaterial=roseFire;
                fire.transform.localScale=Vector3.one*1.42f;
                fire.transform.rotation=Quaternion.identity;
                continue;
            }
            ritualSparks[j].sprite=venom[(EnergyFrame+j)&3];
            ritualSparks[j].transform.localScale=Vector3.one*.32f;
            ritualSparks[j].transform.rotation=Quaternion.Euler(0,0,time*215+180*j);
        }
        if(m) { FlyRig(f,dt,tint); return; }
        var extra=limbs[5].transform;
        extra.localPosition=new Vector2(-.032f,-.2f);
        extra.localScale=Vector3.one*1.85f;
        // Keep the haft outside the beak during the volley. Follow the hand into the sweep.
        float sweep=f.attack==PlagueVolley?80:128;
        extra.localRotation=Quaternion.Euler(0,0,-33+91*elbow+sweep*wrist);
    }

    public static int SummonLife(int wave) => wave==1?2:3;
    public static void BreakSeal(Foe f) {
        f.start=f.pos;
        f.target=AltarLanding(2);
        Enter(f,Descending,Crossing);
    }
    void HuntSummon(Foe f,int j,float dt)
    {
        bool bat=j==1;
        Vector2 target=s.position[party==2 && Vector2.Distance(s.position[1],f.pos)<Vector2.Distance(s.position[0],f.pos)?1:0];
        f.timer-=AttackClock(f,dt);
        if(f.cycle==Patrol) {
            float speed=s.foes[0].wave==1?2.7f:3.4f;
            f.pos.x=Mathf.MoveTowards(f.pos.x,target.x,dt*speed);
            float altitude=Mathf.Clamp(target.y+(bat?.44f:0),2.04f,5.25f);
            f.pos.y=Mathf.MoveTowards(f.pos.y,altitude,dt*4);
            if(f.timer<=0 && Mathf.Abs(target.x-f.pos.x)<3.7f) {
                f.start=f.pos;
                f.target=new Vector2(target.x,Mathf.Clamp(target.y,1.85f,5.3f));
                Enter(f,Warning,.82f);
            }
        } else if(f.cycle==Warning) {
            if(f.timer<=0) Enter(f,Strike,StrikeDuration(pack[j].kind));
        } else if(f.cycle==Strike) {
            float u=Mathf.Clamp01(1-f.timer/StrikeDuration(pack[j].kind));
            f.pos=Vector2.Lerp(f.start,f.target,u);
            if(!bat) f.pos.y+=4*u*(1-u);
            for(int i=0;i<party;i++)
                if(Vector2.Distance(s.position[i],f.pos)<.85f) Damage(i,Mathf.Sign(s.position[i].x-f.pos.x));
            if(f.timer<=0) Enter(f,Recover,1);
        } else if(f.timer<=0) Enter(f,Patrol,.55f);
    }

    void InitChapel()
    {
        if(!chapel) chapel=new Material(Resources.Load<Shader>("Belfry"));
        sealAura=Shape("Aura de sangre",default,6,6,"FF0022",3);
        sealAura.sprite=halo;
        for(int j=0;j<sealFlames.Length;j++) {
            var flame=sealFlames[j]=Shape("Sello",default,1,1,"FF1227",4);
            flame.sprite=halo;
        }
        for(int j=0;j<plumes.Length;j++) {
            var ember=plumes[j]=Shape("Erupción",default,1,1,"FF802D",-18);
            ember.sprite=halo;
        }
    }

    void AnimateChapel(Foe f,bool warning,bool strike,float u)
    {
        float time=s.weatherTime;
        bool bells=f.attack==Convergence || f.attack==Toll;
        float windup=f.hp<=MesiferLife(party)/2?1.03f:1.42f;
        float heat=bells?(warning?Mathf.Clamp01(1-f.timer/windup):strike?1-u:0):0;
        chapel.SetFloat("_Clock",time);
        chapel.SetFloat("_Heat",heat);
        var centre=(Vector2)rigRoot.position+Vector2.up*2.15f;
        sealAura.transform.position=centre;
        sealAura.color=new Color(1,0,.05f,guard);
        for(int j=0;j<sealFlames.Length;j++) {
            float a=j*Mathf.PI*2/sealFlames.Length+time*2;
            var flame=sealFlames[j];
            flame.transform.position=centre+new Vector2(2.16f*Mathf.Cos(a),2.6f*Mathf.Sin(a));
            flame.transform.localScale=Vector3.one*guard*(1.45f+.46f*Mathf.Sin(6*a+time*7));
            flame.sortingOrder=Mathf.Sin(a)>0?4:8;
        }
        for(int j=0;j<plumes.Length;j++) {
            float p=Mathf.Repeat(time*.69f+j*.37f,1);
            var tr=plumes[j].transform;
            tr.position=new Vector2((j%3-1)*8+Mathf.Sin(j*8+p*3)*p,-4.7f+p*(2.3f+j%3*.32f));
            tr.localScale=new Vector3(.35f,1.4f,1)*(1-p*p);
        }
    }
}
