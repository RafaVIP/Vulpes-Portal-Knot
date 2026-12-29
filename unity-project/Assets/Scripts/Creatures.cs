using System;
using System.Collections.Generic;
using UnityEngine;

public partial class KnotGame
{
    [Serializable] sealed class CreatureSheet
    {
        public int id;
        public string name,attack;
        public float wind,strike,rest;
        public bool air;
        [NonSerialized] public Sprite[] frames;
        [NonSerialized] public Sprite payload;
        public float Height => id==9?2.48f:id==2?2.14f:id is 11 or 22 or 47 ? 1.86f : 1.46f;
        public float Lift => id==21?4.15f:id is 6 or 17 or 37 ? .86f:air ? 2.1f : Height*.47f;
        public float Duration(int cycle) => cycle==Warning?wind:cycle==Strike?strike:rest;
        public int Frame(Foe f)
        {
            float u=Mathf.Clamp01(1-f.timer/Duration(f.cycle));
            return f.cycle switch {
                Warning=>Math.Min(11,(int)(u*12)),
                Strike=>12+Math.Min(17,(int)(u*18)),
                Recover=>30+Math.Min(9,(int)(u*10)),
                Stagger=>35,_=>0
            };
        }
    }
    readonly Dictionary<int,CreatureSheet> sheets=new();
    CreatureSheet LoadCreature(int id)
    {
        if(sheets.TryGetValue(id,out var sheet)) return sheet;
        string path="Bestiary/F"+id;
        sheet=JsonUtility.FromJson<CreatureSheet>(Resources.Load<TextAsset>(path+"Info").text);
        sheet.wind=id==4?.44f:Mathf.Max(.48f,sheet.wind*.72f);
        sheet.rest*=id==19?.52f:.84f;
        var bytes=Resources.Load<TextAsset>(path);
        var tex=new Texture2D(2,2,TextureFormat.RGBA32,false){filterMode=FilterMode.Bilinear};
        if(!tex.LoadImage(bytes.bytes,true)) throw new InvalidOperationException(path);
        Resources.UnloadAsset(bytes);
        sheet.frames=new Sprite[40];
        for(int i=0;i<40;i++) sheet.frames[i]=Sprite.Create(tex,
            new Rect(i%8*160,(4-i/8)*160,160,160),new Vector2(.5f,70/160f),78,0,SpriteMeshType.FullRect);
        if(id==9)PrepareOre();
        if(id is 24 or 26 or 27){
            var payload=Resources.Load<TextAsset>(path+"Gear");
            var gear=new Texture2D(2,2,TextureFormat.RGBA32,false);
            gear.LoadImage(payload.bytes,true);
            Resources.UnloadAsset(payload);
            sheet.payload=Sprite.Create(gear,new Rect(0,0,128,128),Vector2.one*.5f,128,0,SpriteMeshType.FullRect);
        }
        sheets.Add(id,sheet);
        return sheet;
    }
    void ClearCreatures()
    {
        foreach(var sheet in sheets.Values){
            if(sheet.payload){Destroy(sheet.payload.texture);Destroy(sheet.payload);}
            Destroy(sheet.frames[0].texture);
            foreach(var sprite in sheet.frames) Destroy(sprite);
        }
        sheets.Clear();
    }
    static float Progress(float u,float start=0,float end=1)=>Mathf.Clamp01((u-start)/(end-start));
    static Vector2 Across(Foe f)=>Vector2.right*(f.attack==0?-1:f.attack);
    static float ActionTime(Threat t,Foe f)=>Mathf.Clamp01(1-f.timer/(f.reflected?.46f:t.sheet.Duration(f.cycle)));
    float Lane(Threat t)=>Mathf.Max(.1f,surfaces[t.index].width*.5f-.51f-Mathf.Abs(t.offset));

    // Advance the same clock used by the pose sheet, projectiles and collision tests.
    // Buffs may stack, but cannot erase the anticipation or shorten player interrupts.
    public static float CreatureStep(int level,Foe f,float dt,float wind,bool boosted)
    {
        float step=AttackClock(f,dt)*(boosted?1.4f:1);
        if(level<6) return step;
        if(f.reflected || f.cycle==Stagger) return dt;
        int tier=level-6;
        return f.cycle switch {
            Warning=>Mathf.Min(step*(1.23f+.05f*tier),dt*wind/.4f),
            Strike=>Mathf.Min(step*(1.10f+.025f*tier),dt*1.45f),
            Recover=>step*(1.32f+.06f*tier),
            _=>step*1.5f
        };
    }

    const float DrumRange=18;
    static bool Rooted(int id)=>id is 12 or 14 or 15 or 28 or 31 or 38 or 43 or 46;
    float Beat(Threat t)=>s.foeTime*(1.85f+.08f*(t.sheet.id%5))+t.index*2.4f;

    Vector2 PatrolPoint(Threat t,Vector2 home,Vector2 target,bool tracking)
    {
        int id=t.sheet.id;
        float beat=Beat(t);
        if(Rooted(id)) return home;
        float reach=Mathf.Min(Lane(t),t.sheet.air?2.35f:1.8f);
        float dx=target.x-home.x;
        float offset=reach*Mathf.Sin(beat);
        if(tracking){
            float spacing=id is 22 or 32 or 36 or 42 or 47?1.05f:3.1f;
            offset=Mathf.Clamp(dx-Mathf.Sign(dx)*spacing+.32f*Mathf.Sin(beat),-reach,reach);
        }
        float rise=t.sheet.air?.27f*Mathf.Sin(beat*1.48f):0;
        return home+new Vector2(offset,rise);
    }

    // A charge starts from the current patrol position, not the centre of the ledge.
    float ChargeDistance(Threat t,Foe f)
    {
        float available=Lane(t)-Across(f).x*(f.start.x-Perch(t).x);
        return Mathf.Clamp(Mathf.Abs(f.target.x-f.start.x)-.65f,0,Mathf.Max(0,available));
    }

    // A pursuer remembers its last landing. Only commit a jump onto a solid neighbour
    // closer to the runner. Never cross a sealed passage or chase through a ceiling.
    bool FollowRunner(Threat t,Foe f,Vector2 target,float dt)
    {
        if(Rooted(t.sheet.id) || t.sheet.id==21) return false;
        if(f.leapTo<0 || f.leapTo>plan.floors.Length) f.leapTo=0;
        if(f.leapTo!=0) {
            int next=f.leapTo-1;
            Vector2 end=Base(next)+Vector2.up*t.sheet.Lift;
            float u=f.leapAge=Mathf.Min(1,f.leapAge+dt*6.5f/Mathf.Max(2,Vector2.Distance(f.takeoff,end)));
            f.pos=Vector2.Lerp(f.takeoff,end,u)+Vector2.up*(4*u*(1-u)*(t.sheet.air?.45f:1.65f));
            if(u>=1) {
                f.perch=f.leapTo; f.leapTo=0; f.timer=.1f;
                t.index=next; t.offset=0;
            }
            return true;
        }
        var floor=Base(t.index);
        var d=target-floor;
        bool close=Mathf.Abs(d.y-.55f)<2.05f && Mathf.Abs(d.x)<8;
        if(close) f.pursuit=7;
        else f.pursuit=Mathf.Max(0,f.pursuit-dt);
        if(f.pursuit<=0 || s.levelId<6 || f.cycle!=Patrol || f.timer>.15f ||
            Mathf.Abs(d.x)<surfaces[t.index].width*.5f+.45f && Mathf.Abs(d.y-.55f)<2.5f) return false;
        float best=d.sqrMagnitude;
        int choice=-1;
        for(int j=0;j<plan.floors.Length;j++) {
            if(j==t.index || !surfaces[j].solid.enabled || surfaces[j].kind=="e") continue;
            var point=Base(j);
            var step=point-floor;
            if(step.y>3.25f || step.y< -5 || Mathf.Abs(step.x)>12 ||
                Mathf.Abs(step.x)>(surfaces[j].width+surfaces[t.index].width)*.5f+4.5f) continue;
            float distance=(point-target).sqrMagnitude;
            if(distance+.1f>=best || BlockedCrossing(f.pos,point+Vector2.up*.6f)) continue;
            best=distance;choice=j;
        }
        if(choice<0) return false;
        f.leapTo=choice+1; f.takeoff=f.pos; f.leapAge=0;
        f.attack=target.x<f.pos.x?-1:1;
        return true;
    }

    void AdvanceCreature(Threat t,Foe f,float dt,ref int active)
    {
        int index=t.nest;
        if(Grove) {
            t.sheet=LoadCreature(f.seedKind);
            t.offset=f.takeoff.x;
        } else {
            if(f.perch<0 || f.perch>plan.floors.Length) f.perch=0;
            t.index=f.perch>0?f.perch-1:plan.nests[index];
            t.offset=f.perch>0?0:plan.NestOffset(index);
        }
        var sheet=t.sheet;
        int id=sheet.id;
        Vector2 home=Perch(t);
        int who=party==2 && (home-s.position[1]).sqrMagnitude<(home-s.position[0]).sqrMagnitude?1:0;
        var target=s.position[who];
        float range=(target-home).magnitude;
        if(!flight && FollowRunner(t,f,target,dt)){
            for(int i=0;i<party;i++) BlockContact(i,f.pos,false);
            return;
        }
        if(flight || range>16 && f.pursuit<=0) {
            f.pos=home;f.reflected=false;Enter(f,Patrol,.12f);return;
        }
        bool hunt=s.levelId>=6;
        f.timer-=CreatureStep(s.levelId,f,dt,sheet.wind,s.foeTime<f.hasteUntil);
        if(f.cycle==Patrol){
            float height=Mathf.Abs(target.y-Base(t.index).y-.55f);
            bool near=height<(hunt?(sheet.air?3.1f:2.05f):1.75f);
            bool tracking=near && range<10;
            var goal=hunt?PatrolPoint(t,home,target,tracking):home;
            if(f.pursuit>0 && tracking && id is not (1 or 4 or 5 or 24 or 42)) {
                float dx=target.x-home.x;
                float gap=id is 0 or 8 or 10 or 16 or 22 or 32 or 47?.75f:2.25f;
                goal.x=home.x+Mathf.Clamp(dx-Mathf.Sign(dx)*gap,-Lane(t),Lane(t));
            }
            f.pos=Vector2.MoveTowards(f.pos,goal,dt*(hunt?3.6f:5));
            float look=hunt?(tracking?target.x:goal.x)-f.pos.x:target.x-home.x;
            if(!hunt || Mathf.Abs(look)>.06f) f.attack=look<0?-1:1;
            float distance=hunt?Vector2.Distance(target,f.pos):range;
            float sight=hunt?8.1f+.18f*(s.levelId-6):7;
            if(id!=36 && f.timer<=0 && distance<sight && near && active<2+(s.levelId>=4?1:0)+(s.levelId>=8?1:0)){
                if(hunt)f.attack=target.x<f.pos.x?-1:1;
                f.start=f.pos;
                f.target=target;
                if(id is 1 or 18 or 24 or 43){
                    var support=Physics2D.Raycast(target,Vector2.down,2.3f,1<<Ground);
                    if(support.collider)f.target.y=support.point.y+.5f;
                }
                if(id==42){
                    float leap=Mathf.Clamp(s.lastLeap.y,6,14);
                    float gravity=Mathf.Max(1,Mathf.Abs(Physics2D.gravity.y*bodies[who].gravityScale));
                    float shift=f.start.x-home.x;
                    float travel=Mathf.Abs(s.lastLeap.x)>.1f?s.lastLeap.x*2*leap/gravity:target.x-f.start.x;
                    f.emberA=new Vector2(Mathf.Clamp(travel,-Lane(t)-shift,Lane(t)-shift),Mathf.Clamp(leap*leap/(2*gravity),.8f,3.3f));
                }
                f.hitMask=0;f.reflected=false;
                Enter(f,Warning,sheet.wind);active++;
                if(range<5) Tone(.66f);
            }
        } else if(f.cycle==Warning){
            if(id==24 || id==18) {
                f.target=Vector2.MoveTowards(f.target,target,dt*(id==24?12:18));
                if(id==18 && f.timer<=0) f.target=target;
            }
            if(id==24)f.pos=Vector2.Lerp(f.start,new Vector2(f.target.x,home.y+.58f),Mathf.SmoothStep(0,1,ActionTime(t,f)));
            if(f.timer<=0) Enter(f,Strike,sheet.strike);
        } else if(f.cycle==Strike){
            float u=ActionTime(t,f);
            if(f.reflected){
                if(u>=1){Wound(f,2,f.reflectedBy);f.impactAt=s.time;}
                return;
            }
            if(id==0) f.pos=f.start+Across(f)*Mathf.Min(4,Lane(t))*Mathf.SmoothStep(0,1,u);
            if(id is 4 or 5){
                float v=Mathf.SmoothStep(0,1,u);
                f.pos=Vector2.Lerp(f.start,f.target+Across(f)*1.3f,v);
                if(id==5)f.pos.y=home.y-1.61f*Mathf.Min(1,u*5);
            }
            if(id is 8 or 10){
                float slide=id==10?Mathf.Sin(u*Mathf.PI):u;
                f.pos=f.start+Across(f)*(Lane(t)*slide);
            }
            if(id==16)f.pos=f.start+Across(f)*(Lane(t)*u);
            if(id==24){
                if(u<.48f) f.target=Vector2.MoveTowards(f.target,target,dt*8);
                f.pos=new Vector2(f.target.x,home.y+.58f);
            }
            if(id==22)f.pos=f.start+Across(f)*(ChargeDistance(t,f)*Mathf.SmoothStep(0,1,Progress(u,0,.51f)));
            if(id==29)f.pos=Vector2.Lerp(f.start,f.target,Mathf.SmoothStep(0,1,u*2.5f));
            if(id==32)f.pos=f.start+Across(f)*(ChargeDistance(t,f)*Mathf.SmoothStep(0,1,u*3))+Vector2.up*(.73f*Mathf.Sin(Mathf.PI*Mathf.Min(1,u*3)));
            if(id==42)f.pos=InkLeap(f,u);
            Pattern(t,f,u,false);
            if(f.cycle==Strike && f.timer<=0 && !f.reflected)Enter(f,Recover,sheet.rest);
        } else {
            f.pos=Vector2.MoveTowards(f.pos,home,dt*6);
            if(f.timer<=0)Enter(f,Patrol,id==19?.09f:.18f+.035f*(t.index%4));
        }
        if(id==31 && f.cycle!=Strike){
            if(f.cycle==Patrol)f.hitMask=0;
            Pattern(t,f,0,false);
        }
        for(int i=0;i<party && f.hp>0;i++){
            if(IceDashing(i))continue;
            var b=bodies[i];
            var delta=b.position-f.pos;
            bool stomp=b.linearVelocity.y< -1.5f && delta.y>.2f;
            if(f.cycle!=Stagger && delta.sqrMagnitude<1 && stomp){
                // Stomp bounces the hero off the creature without wounding it.
                b.linearVelocity=new Vector2(b.linearVelocity.x,9);
                break;
            }
            BlockContact(i,f.pos,false);
        }
    }
    void DrawCreature(Threat t,Foe f)
    {
        foreach(var sr in t.trail)sr.enabled=false;
        t.aura.enabled=false;
        var sheet=t.sheet;
        t.body.enabled=f.hp>0;
        if(f.reflected && f.impactAt>0 && s.time-f.impactAt<.4f)
            DrawReturn(t,f.start,f.target,f.target,1,s.time-f.impactAt);
        if(f.hp<=0){
            if(sheet.id==36 && f.cycle==Strike && f.timer>0)Pattern(t,f,ActionTime(t,f),true);
            return;
        }
        t.body.sprite=sheet.frames[sheet.Frame(f)];
        t.body.flipX=sheet.id==7?f.attack<0:f.attack>0;
        t.body.transform.position=f.pos;
        t.body.transform.localScale=Vector3.one*sheet.Height;
        if(s.levelId>=6){
            var tr=t.body.transform;
            tr.localRotation=Quaternion.identity;
            if(f.cycle==Patrol && !f.Stunned(s.time)){
                float phase=Beat(t);
                float sway=Mathf.Sin(phase);
                float step=Mathf.Sin(phase*(Rooted(sheet.id)?1.6f:4));
                float stretch=sheet.air?.025f*sway:.045f*step;
                tr.localScale=new Vector3(1-stretch*.6f,1+stretch,1)*sheet.Height;
                tr.localRotation=Quaternion.Euler(0,0,sheet.air?6*sway:3*step);
                // Keep feet planted as the torso rises, including stationary sentries.
                if(!sheet.air)tr.position=f.pos+Vector2.up*(sheet.Lift*stretch);
            }
        }
        t.body.color=f.Stunned(s.time)?Ink("88CCFF"):f.cycle==Stagger?Ink("FFADAC"):Color.white;
        if(sheet.id==1){
            for(int k=0;k<9;k++){
                var link=f.pos+new Vector2(-.21f*Across(f).x,.58f+.093f*k);
                MarkEffect(t.trail[k],shock,link,k%2==0?.1f:.06f,.16f,"D5A464");
            }
        }
        if(f.hasteUntil>s.foeTime){
            MarkEffect(t.aura,halo,f.pos,2.85f,2.85f,"FFFFFF",.66f+.12f*Mathf.Sin(13*s.foeTime));
        }
        if(f.Stunned(s.time))return;
        if(sheet.id==1 && f.cycle!=Strike)MarkEffect(t.shot,halo,f.pos+Vector2.up*1.37f,.54f,.52f,"FFDB88");
        if(f.cycle==Warning){
            float p=ActionTime(t,f);
            var zone=f.target+Vector2.down*.44f;
            if(sheet.id is 2 or 11)zone=f.start+Across(f)*1.45f-Vector2.up*sheet.Lift;
            if(sheet.id==47)zone=f.start-Vector2.up*sheet.Lift;
            MarkEffect(t.aim,shock,zone,sheet.id==43?3.8f:1.5f,.28f,"FFB75B",.55f+.4f*p);
            if(sheet.id==18)for(int k=0;k<2;k++)
                MarkEffect(t.trail[k],shock,zone+Vector2.right*(k==0?-1.12f:1.12f),1.2f,.23f,"95EFFF");
            if(sheet.id==26)MarkEffect(t.trail[0],streak,f.pos+Across(f)*3.7f,7.3f,.07f,"BDFDFF",p);

        }
        if(sheet.id==31 && f.cycle!=Strike)Pattern(t,f,0,true);
        if(f.cycle!=Strike)return;
        float u=ActionTime(t,f);
        if(f.reflected)DrawReturn(t,f.start,f.target,Vector2.Lerp(f.start,f.target,u),u,-1);
        else Pattern(t,f,u,true);
    }
    static void MarkEffect(SpriteRenderer sr,Sprite image,Vector2 pos,float w,float h,string tint,float alpha=1,float angle=0)
    {
        sr.enabled=true;
        sr.sprite=image;
        var color=Ink(tint);color.a=alpha;sr.color=color;
        sr.transform.position=pos;
        sr.transform.localScale=new Vector3(w,h,1);
        sr.transform.rotation=Quaternion.Euler(0,0,angle);
    }
    // The host samples the same geometry that both clients draw. Once per player per attack.
    void Contact(Threat t,Foe f,Vector2 a,Vector2 b,float radius,bool projectile=false,float force=0,bool harmless=false)
    {
        if(f.reflected||f.cycle!=Strike && t.sheet.id!=31)return;
        if(projectile && OpenLink(0) && OpenLink(1)){
            for(int j=0;j<2;j++)if(SegmentDistance(Mouth(j),a,b)<radius+.43f){
                ReturnShot(f,Mouth(1-j),0);return;
            }
        }
        for(int i=0;i<party;i++){
            if(IceDashing(i)||(f.hitMask&(1<<i))!=0)continue;
            var p=bodies[i].position;
            if(SegmentDistance(p,a,b)>radius+.36f)continue;
            if(f.hp>0 && !harmless && s.reflect>0){
                if(projectile)ReturnShot(f,a,Hero(i));
                else Wound(f,1,Hero(i));
                return;
            }
            f.hitMask|=1<<i;
            float side=Mathf.Sign(p.x-f.pos.x);
            if(!harmless)Damage(i,side,EnemyDamage(s.levelId));
            if(projectile && force==0 && !harmless) force=4.6f;
            if(t.sheet.id==26) {
                var pull=(f.pos-p).normalized*12;
                bodies[i].linearVelocity=s.velocity[i]=pull+Vector2.up*2;
                dash[i]=Mathf.Clamp((f.pos-p).magnitude/12,.09f,.36f);
            } else if(force!=0){
                bodies[i].linearVelocity=s.velocity[i]=new Vector2(side*force,bodies[i].linearVelocity.y);
                dash[i]=.17f;
            }
        }
    }
    void ReturnShot(Foe f,Vector2 origin,int owner)
    {
        f.reflected=true;f.reflectedBy=owner;f.start=origin;f.target=f.pos;
        f.timer=.46f;Tone(1.46f);
    }
    void Pulse(Foe f,float radius,float push,bool safe)
    {
        for(int i=0;i<party;i++){
            var body=bodies[i];
            if((f.hitMask&(1<<i))!=0 || IceDashing(i) || Mathf.Abs(Vector2.Distance(body.position,f.pos)-radius)>.39f)continue;
            f.hitMask|=1<<i;
            float side=Mathf.Sign(body.position.x-f.pos.x);
            if(!safe)Damage(i,side,EnemyDamage(s.levelId));
            if(push==0)continue;
            body.linearVelocity=s.velocity[i]=new Vector2(side*push,body.linearVelocity.y);
            dash[i]=.22f;
        }
    }
    // These projectiles outlive their launch animation. Their lifetime depends on
    // collision and map bounds, not the firing creature's next attack.
    readonly List<SpriteRenderer> shots=new();
    void LaunchShot(Threat t,Foe f)
    {
        int id=t.sheet.id;
        Vector2 dir=Across(f);
        var start=f.start+dir*.43f;
        if(id==27) start.y=f.start.y-t.sheet.Lift+.39f;
        s.missiles.Add(new GameState.Missile {
            source=t.nest,kind=id,point=start,
            speed=id==20?AimLane(f)*14:id==15?dir*6.8f+Vector2.up*6:dir*7.4f
        });
    }
    void MoveShots(float dt)
    {
        if(plan==null && !Grove) return;
        for(int j=s.missiles.Count-1;j>=0;j--) {
            var shot=s.missiles[j];
            var prev=shot.point;
            if(shot.kind==15) shot.speed.y-=21*dt;
            var next=prev+shot.speed*dt;
            bool gone=Grove?Mathf.Abs(next.x)>10.4f || next.y< -1:next.x< -plan.ox || next.x>plan.w-plan.ox || next.y< -plan.oy ||
                next.y>plan.h-plan.oy || BlockedCrossing(prev,next);
            if(!gone && shot.kind!=20 && shot.speed.y<=0) {
                bool barrel=shot.kind==27;
                float height=barrel?.39f:.22f;
                var floor=Physics2D.Raycast(new Vector2(next.x,prev.y+.12f),Vector2.down,
                    height+.12f+(barrel?.24f:prev.y-next.y),1<<Ground);
                if(floor && floor.point.y<=prev.y+.06f) {
                    next.y=floor.point.y+height;
                    if(!barrel) shot.speed.y=6.5f;
                } else if(barrel) gone=true;
            }
            shot.point=next;
            shot.spin-=shot.speed.x*145*dt;
            float radius=shot.kind==27?.7f:.56f;
            if(!gone && OpenLink(0) && OpenLink(1)) {
                for(int k=0;k<2;k++) if(SegmentDistance(Mouth(k),prev,next)<radius) {
                    var source=s.foes[shot.source];
                    if(source.hp>0) {
                        ReturnShot(source,Mouth(1-k),0);
                        source.cycle=Strike;
                    }
                    gone=true; break;
                }
            }
            for(int i=0;i<party && !gone;i++) {
                if(IceDashing(i) || SegmentDistance(bodies[i].position,prev,next)>radius) continue;
                if(s.reflect>0) {
                    var source=s.foes[shot.source];
                    if(source.hp>0) { ReturnShot(source,next,Hero(i));source.cycle=Strike; }
                } else {
                    float side=Mathf.Sign(shot.speed.x);
                    Damage(i,side,EnemyDamage(s.levelId));
                    bodies[i].linearVelocity=s.velocity[i]=new Vector2(side*4.6f,bodies[i].linearVelocity.y);
                    dash[i]=.15f;
                }
                gone=true;
            }
            if(gone) s.missiles.RemoveAt(j);
        }
    }
    void DrawShots()
    {
        while(shots.Count<s.missiles.Count) shots.Add(Shape("Proyectil",default,1,1,"FFFFFF",6));
        for(int j=0;j<shots.Count;j++){
            var sr=shots[j];
            sr.enabled=j<s.missiles.Count;
            if(!sr.enabled) continue;
            var m=s.missiles[j];
            if(m.kind==27) MarkEffect(sr,pack[m.source].sheet.payload,m.point,1.14f,1.14f,"FFFFFF",1,m.spin);
            else if(m.kind==20) MarkEffect(sr,streak,m.point,1.38f,.29f,"D3FBFF",1,Bearing(m.speed));
            else MarkEffect(sr,ember,m.point,.57f,.57f,"D7FF84",1,m.spin);
        }
    }
    static Vector2 InkLeap(Foe f,float u) =>
        f.start+Vector2.right*(f.emberA.x*u)+Vector2.up*(4*f.emberA.y*u*(1-u));
    static Vector2 AimLane(Foe f)
    {
        var delta=f.target-f.start;
        return new Vector2(Across(f).x*Mathf.Max(.65f,Mathf.Abs(delta.x)),Mathf.Clamp(delta.y,-2,2)).normalized;
    }
    void Pattern(Threat t,Foe f,float u,bool draw,bool preview=false)
    {
        float clock=preview?Time.unscaledTime:s.foeTime;
        int energyFrame=(int)(clock*18)&3;
        float lane=preview?5:Lane(t);
        // Reuse the actual attack geometry in the guide without spawning a level.
        void MarkEffect(SpriteRenderer sr,Sprite image,Vector2 pos,float w,float h,string tint,float alpha=1,float angle=0)
        {
            if(preview) GuideEffect(image,pos,w,h,tint,alpha,angle);
            else KnotGame.MarkEffect(sr,image,pos,w,h,tint,alpha,angle);
        }
        void BeamSegment(SpriteRenderer beam,Vector2 start,Vector2 end,string color)
        {
            var delta=end-start;
            MarkEffect(beam,bolts[energyFrame],(start+end)*.5f,delta.magnitude,.75f,color,1,Bearing(delta));
        }

        int id=t.sheet.id;
        Vector2 dir=Across(f),up=Vector2.up,foot=f.start-up*t.sheet.Lift;
        float reach=Mathf.Clamp(Mathf.Abs(f.target.x-f.start.x),.55f,lane);
        Vector2 landing=foot+dir*reach;
        switch(id){
        case 4:case 5:
            if(!draw)Contact(t,f,f.pos,f.pos,.45f);
            break;
        case 6: {
            var end=f.pos+AimLane(f)*7;
            if(draw)MarkEffect(t.shot,bolts[energyFrame],(f.pos+end)/2,7,.85f,"FFE473",1,Bearing(end-f.pos));
            else Contact(t,f,f.pos,end,.15f,true);
            break;}
        case 7:{
            float r=6.6f*u;
            if(draw)MarkEffect(t.shot,shock,f.pos,2.32f*r,2.32f*r,"A7EAFF",1-u*.72f);
            else Pulse(f,r,10,true);
            break;}
        case 8:case 10:
            if(!draw)Contact(t,f,f.pos,f.pos+dir*.36f,.44f);
            break;
        case 9:
            for(int k=0;k<2;k++){
                float v=(u-k*.16f)/.84f;
                if(v<0||v>1)continue;
                var rock=Vector2.Lerp(f.start,landing+dir*(k==0?-.6f:.6f),v)+up*((k==0?8:5)*v*(1-v)+.22f);
                if(draw)MarkEffect(t.trail[k],ore,rock,.72f,.71f,"FFFFFF",1,v*400);
                else Contact(t,f,rock,rock,.23f,true);
            }
            break;
        case 11:
            if(u>=.39f){
                float v=Progress(u,.39f);
                var q=foot+dir*(1.38f+5*v)+up*.21f;
                if(draw){
                    for(int k=0;k<6;k++)MarkEffect(t.trail[k],ember,q-dir*.14f*k,.5f,.86f-.09f*k,"FF973D",1-k*.14f);
                }else Contact(t,f,q,q-dir*.53f,.26f);
            }
            break;
        case 12:case 14:{
            float extent=id==12?1.36f:5.6f;
            var tip=f.start+AimLane(f)*(extent*Mathf.Sin(u*Mathf.PI));
            if(draw){
                if(id==14)for(int k=0;k<9;k++){
                    var a=Vector2.Lerp(f.start,tip,k/9f)+up*(.19f*Mathf.Sin(k+u*6));
                    var b=Vector2.Lerp(f.start,tip,(k+1)/9f)+up*(.19f*Mathf.Sin(k+1+u*6));
                    MarkEffect(t.trail[k],square,(a+b)*.5f,(b-a).magnitude+.065f,.125f,k%2==0?"8CA438":"C6D758",1,Bearing(b-a));
                }
            }else if(u>.15f && u<.83f)Contact(t,f,f.start,tip,.32f);
            break;}
        case 13:{
            float r=2.45f*Mathf.SmoothStep(0,1,u);
            if(draw){
                MarkEffect(t.aim,shock,f.pos,2.3f*r,2.3f*r,"C7FF69",1-u);
                for(int k=0;k<9;k++)MarkEffect(t.trail[k],ember,f.pos+new Vector2(Mathf.Cos(k*.7f),Mathf.Sin(k*.7f))*r,.67f,.69f,"A6E755",1-u);
            }else if(u<.85f)Contact(t,f,f.pos,f.pos,r);
            break;}
        case 15:case 20:case 27:
            if(!draw && (f.hitMask&8)==0 && u>=(id==27?4f/18:0)){
                LaunchShot(t,f); f.hitMask|=8;
            }
            break;
        case 16:
            if(!draw)Contact(t,f,f.pos,f.pos+dir*.37f,.4f);
            break;
        case 17:{
            if(draw)MarkEffect(t.shot,streak,f.pos+dir*3.9f,8,.38f,"A8FFFF",1,Bearing(dir));
            else Contact(t,f,f.pos,f.pos+dir*7.8f,.13f,true);
            break;}
        case 18:
            for(int k=0;k<3;k++){
                float v=(u-.18f*k)/.64f;
                var end=f.target+Vector2.right*(k==0?0:k==1?-1:1)*1.12f-up*.48f;
                var p=end+up*(.28f+3.2f*(1-Mathf.Pow(Mathf.Clamp01(v),2)));
                if(v>1)continue;
                if(draw){
                    MarkEffect(t.trail[2*k],shock,end,1.2f,.21f,"95EFFF");
                    MarkEffect(t.trail[2*k+1],ember,p,.69f,1.09f,"89E4FF");
                }else if(v>0)Contact(t,f,p,p,.39f,true);
            }
            break;
        case 19:
            if(!draw && u>=.5f && (f.hitMask&4)==0) f.hitMask=4;
            if(draw)for(int k=0;k<9;k++){
                float v=(u*1.84f+k*.39f)%1;
                MarkEffect(t.trail[k],streak,f.pos+dir*(6*v)+up*(.2f*k-1.65f),2,.2f,"89FFFF",.86f,Bearing(dir));
            }else Contact(t,f,f.pos-up,f.pos-up+dir*6,1,false,6,true);
            break;
        case 24:{
            if(u<1f/18)return;
            var anchor=Vector2.Lerp(f.pos-up*.42f,f.target-up*.11f,Mathf.Pow(Progress(u,.056f,.83f),2));
            if(draw)MarkEffect(t.shot,t.sheet.payload,anchor,1.17f,1.17f,"FFFFFF");
            else Contact(t,f,anchor,anchor,.41f,true);
            break;}
        case 25:
            for(int k=0;k<2;k++){
                float v=(u-k*.16f)/.84f;
                if(v<0||v>1)continue;
                var p=foot+AimLane(f)*(.55f+7.3f*v)+up*(.33f+.47f*k);
                if(draw)MarkEffect(t.trail[k],ember,p,.51f,.51f,"FF944B");
                else Contact(t,f,p,p,.22f,true);
            }
            break;
        case 26:{
            float v=Progress(u,0,.43f)*(1-Progress(u,.46f,.96f));
            var p=f.start+AimLane(f)*(.82f+6.4f*v);
            if(draw){
                MarkEffect(t.aim,streak,(f.start+p)/2,Vector2.Distance(p,f.start),.09f,"FFD38B");
                MarkEffect(t.shot,t.sheet.payload,p,.77f,.77f,"FFFFFF",1,Bearing(dir));
            }else Contact(t,f,p,p,.21f,true,-9);
            break;}
        case 21:{
            float r=DrumRange*((2*u)%1);
            if(draw)MarkEffect(t.shot,shock,f.pos,2.32f*r,2.32f*r,"FEFFFF",.67f*(1-r/DrumRange));
            else foreach(var ally in s.foes)
                if(ally!=f && ally.hp>0 && Vector2.Distance(ally.pos,f.pos)<=Mathf.Max(r,u>.9f?DrumRange:0))
                    ally.hasteUntil=s.foeTime+3;
            break;}
        case 22:
            if(draw)break;
            if(u<.51f)Contact(t,f,f.pos,f.pos+dir*.67f,.39f,false,6);
            else if(u>.61f && u<.92f)Contact(t,f,f.pos,f.pos+dir*1.55f,.46f);
            break;
        case 23:{
            float r=6.4f*u;
            if(draw)MarkEffect(t.shot,shock,f.pos,2.32f*r,2.32f*r,"DEFCFF",1-u*.7f);
            else Pulse(f,r,12,true);
            break;}
        case 28:
            for(int k=0;k<3;k++){
                float v=(u-k*.18f)/.64f;
                if(v<0||v>1)continue;
                if(draw)MarkEffect(t.trail[k],shock,f.pos,13*v,13*v,"E6C6FF",1-v*.8f);
                else Pulse(f,5.6f*v,6,false);
            }
            break;
        case 29:
            if(u>.4f){
                if(draw)MarkEffect(t.shot,shock,f.target,2.7f,2.65f,"FFD88D",1-u*.83f);
                else Contact(t,f,f.target,f.target,1.09f);
            }
            break;
        case 30:{
            var end=foot+dir*4.6f+up*.8f;
            if(draw){
                var d=end-f.pos;
                MarkEffect(t.aim,bolts[energyFrame],(end+f.pos)*.5f,d.magnitude,1,"F2ACFF",1,Bearing(d));
                MarkEffect(t.shot,ember,end,.51f,1.1f,"FFDA93");
            }else Contact(t,f,f.pos,end,.16f,true);
            break;}
        case 31:
            for(int k=0;k<2;k++){
                float angle=(k==0?1:-.82f)*Mathf.Cos(clock*3.7f);
                var anchor=f.pos+up*.32f+Vector2.right*(k==0?.32f:-.32f);
                var end=anchor+new Vector2(Mathf.Sin(angle),-Mathf.Cos(angle))*1.96f;
                if(draw){
                    MarkEffect(t.trail[2*k],square,(anchor+end)*.5f,.058f,1.96f,"D49F71",1,angle*Mathf.Rad2Deg);
                    MarkEffect(t.trail[2*k+1],ember,end,.79f,.79f,"FFBE75");
                    MarkEffect(t.trail[4+k],shock,end,.76f,.76f,"E9A25D");
                }else Contact(t,f,end,end,.33f);
            }
            break;
        case 32:
            if(!draw && u>.4f && u<.92f)Contact(t,f,f.pos,f.pos+dir*1.38f,.45f);
            break;
        case 33:{
            var orb=Vector2.Lerp(f.start,f.target+dir*1.6f,u)+up*(.82f*Mathf.Sin(2*Mathf.PI*u));
            if(draw){
                MarkEffect(t.shot,ember,orb,.7f,.7f,"E783FF");
                MarkEffect(t.aim,shock,orb,.88f,.88f,"B78BFF");
            }else Contact(t,f,orb,orb,.27f,true);
            break;}
        case 34:
            for(int k=0;k<9;k++){
                float v=k/8f;
                var p=f.start+dir*(v*4.6f);
                if(draw)MarkEffect(t.trail[k],halo,p,1.94f,.46f+v*4.3f,"A03FC3",.82f);
                else Contact(t,f,p,p,.12f+v*1.23f);
            }
            break;
        case 35:{
            float r=5.8f*(1-u);
            if(draw)MarkEffect(t.shot,shock,f.pos,2.32f*r,2.32f*r,"EA86FF",.84f);
            else Pulse(f,r,-6,true);
            break;}
        case 40:{
            var bounce=foot+dir*2.54f+up*.08f;
            var end=bounce+dir*3.4f+up*2.75f;
            if(draw){
                BeamSegment(t.trail[0],f.start,bounce,"FFE78C");
                BeamSegment(t.trail[1],bounce,end,"FFD3A6");
                MarkEffect(t.shot,ember,bounce,.75f,.75f,"FFFFC3");
            }else {
                Contact(t,f,f.start,bounce,.13f,true);
                Contact(t,f,bounce,end,.13f,true);
            }
            break;}
        case 41:
            for(int k=0;k<4;k++){
                float a=(u+k*.25f)*Mathf.PI*2;
                var axis=new Vector2(Mathf.Cos(a),Mathf.Sin(a));
                var p=f.pos+axis*1.47f;
                if(draw){
                    MarkEffect(t.trail[k],streak,p,1.19f,.54f,"FFDA77",1,Bearing(axis)+90);
                    MarkEffect(t.trail[4+k],ember,p,.35f,.35f,"FFFDDA");
                }else Contact(t,f,p,p,.25f);
            }
            break;
        case 42:
            if(!draw)Contact(t,f,f.pos,f.pos,.39f);
            else for(int k=0;k<5;k++){
                var p=InkLeap(f,Mathf.Max(0,u-.027f*(k+1)));
                MarkEffect(t.trail[k],halo,p,1.72f,1.79f,"B063FF",.75f-k*.12f);
            }
            break;
        case 43:{
            float r=1.61f;
            var point=f.target-up*.4f;
            if(draw){
                MarkEffect(t.shot,halo,point,4,4,"FFBA48",1-u);
                MarkEffect(t.aim,shock,point,2.3f*r,1,"FFF3BD",1-u);
                for(int k=0;k<9;k++)MarkEffect(t.trail[k],streak,point+up*(1.7f*u)+dir*(k-4)*.33f,2,.28f,"FFEFB2",1-u,90);
            }else if(u<.53f)Contact(t,f,point-dir*r,point+dir*r,.68f);
            break;}
        case 36:{
            float radius=1.8f*Mathf.SmoothStep(.3f,1,u*3);
            if(draw){
                MarkEffect(t.shot,halo,f.pos,2.6f*radius,2.4f*radius,"BEF752",1-u*.7f);
                for(int k=0;k<9;k++){
                    var p=f.pos+new Vector2(Mathf.Cos(k*.7f),Mathf.Sin(k*.7f)*.58f)*radius*.83f;
                    MarkEffect(t.trail[k],ember,p,.93f,.91f,"B0F956",.68f*(1-u));
                }
            }else Contact(t,f,f.pos,f.pos,radius);
            break;}
        case 37:
            for(int k=0;k<4;k++){
                var axis=new Vector2(k==0?1:k==1?-1:0,k==2?1:k==3?-1:0);
                var p=f.pos+axis*(5.4f*u);
                if(draw)MarkEffect(t.trail[k],ember,p,.62f,.62f,"FF6593");
                else Contact(t,f,p,p,.23f,true);
            }
            break;
        case 38:
            for(int k=0;k<2;k++){
                var p=foot+dir*(k==0?-1.6f:1.6f);
                if(draw)MarkEffect(t.trail[k],streak,p+up*1.85f,4.35f,.83f,"D456FC",1,90);
                else for(int i=0;i<party;i++){
                    var body=bodies[i];
                    var offset=body.position-p;
                    if(IceDashing(i)||Mathf.Abs(offset.x)>.47f||offset.y<0||offset.y>3.65f)continue;
                    body.position=s.position[i]=p+new Vector2(Mathf.Sign(offset.x)*.47f,offset.y);
                    body.linearVelocity=s.velocity[i]=new Vector2(0,body.linearVelocity.y);
                }
            }
            break;
        case 39:
            if(u<.59f){
                float v=u/.59f;
                var p=Vector2.Lerp(f.start,landing,v)+up*(6*v*(1-v));
                if(draw)MarkEffect(t.shot,ember,p,.58f,.58f,"AE8FFF");
                else Contact(t,f,p,p,.2f,true);
            }else{
                float r=1.83f*Mathf.SmoothStep(0,1,Progress(u,.59f,.8f));
                if(draw)MarkEffect(t.shot,ember,landing,2.4f*r,.39f,"B885FE");
                else for(int i=0;i<party;i++){
                    var body=bodies[i];
                    var delta=body.position-landing;
                    if(IceDashing(i)||Mathf.Abs(delta.x)>r||Mathf.Abs(delta.y-.55f)>.39f)continue;
                    var v=body.linearVelocity;
                    v.x=Mathf.Sign(Mathf.Abs(v.x)<.1f?dir.x:v.x)*Mathf.Max(6,Mathf.Abs(v.x));
                    body.linearVelocity=s.velocity[i]=v;
                    dash[i]=.26f;
                }
            }
            break;
        case 44:
            for(int k=0;k<3;k++){
                float v=(u-.21f*k)/.58f;
                if(v<0 || v>1)continue;
                var p=f.start+dir*(.46f+7*v)+up*(.32f-.25f*k);
                float size=k==2?.69f:.48f;
                if(draw)MarkEffect(t.trail[k],ember,p,size,size,k==2?"FFDA81":"F55ADF");
                else Contact(t,f,p,p,size*.4f,k==2);
            }
            break;
        case 45:
            for(int k=0;k<7;k++){
                float a=.34f+(k-3)*.134f;
                var p=f.start+(dir*Mathf.Cos(a)-up*Mathf.Sin(a))*(.45f+u*5.3f);
                if(draw)MarkEffect(t.trail[k],streak,p,.75f,.42f,k%2==0?"FF98E3":"77EAFF",1,Bearing(p-f.pos));
                else Contact(t,f,p,p,.18f,true);
            }
            break;
        case 46:
            for(int k=0;k<9;k++){
                float v=1.5f*u-k*.06f;
                if(v<0||v>1)continue;
                var p=foot+dir*(.61f+v*4.8f)+up*(.28f+.3f*Mathf.Pow(1-v,4));
                if(draw){
                    float h=.8f+.38f*Mathf.Sin(27*clock+k);
                    MarkEffect(t.trail[k],ember,p,.63f,h,"FF802E",1,dir.x*17);
                }else Contact(t,f,p,p,.26f);
            }
            break;
        case 47:
            if(u>=.39f){
                float v=Progress(u,.39f);
                for(int k=0;k<2;k++){
                    var p=foot+dir*((k==0?-1:1)*(.55f+v*6.2f))+up*.14f;
                    if(draw){
                        MarkEffect(t.trail[k],ember,p,.9f,.56f,"FF60C5");
                        MarkEffect(t.trail[2+k],streak,p-dir*(k==0?-1:1)*.6f,1.7f,.29f,"FFA6EC");
                    }else Contact(t,f,p,p,.25f);
                }
            }
            break;
        case 0:
            if(!draw)Contact(t,f,f.pos,f.pos+dir*.38f,.48f);
            break;
        case 1:case 3:{
            bool poison=id==3;
            float fall=poison?.375f:.76f;
            if(!poison)landing=new Vector2(f.target.x,f.target.y-.5f);
            if(u<fall){
                float v=u/fall;
                var orb=Vector2.Lerp(f.start+dir*.36f,landing+up*.13f,v)+up*(poison?1:6)*v*(1-v);
                if(draw)MarkEffect(t.shot,ember,orb,.58f,.58f,poison?"AFFF4B":"FFBF62");
                else Contact(t,f,orb,orb,.21f,true);
            }else{
                float v=Progress(u,fall),r=poison?Mathf.Lerp(.12f,Mathf.Min(1.6f,lane),v):1.3f*Mathf.Sqrt(v);
                if(draw){
                    MarkEffect(t.shot,ember,landing,2.6f*r,poison?.46f:2*r,poison?"93FF40":"FF6B24",poison?1:1-v);
                    MarkEffect(t.aim,shock,landing,2.2f*r,poison?.23f:r,"FFF690");
                    if(!poison)for(int j=0;j<9;j++)MarkEffect(t.trail[j],ember,landing+new Vector2(Mathf.Cos(j*.39f),Mathf.Sin(j*.39f))*r,.22f,.35f,"FFC13B",1-v);
                }else Contact(t,f,landing-dir*r,landing+dir*r,poison?.21f:.57f);
            }
            break;}
        case 2:
            if(u>=.39f && u<.69f){
                var center=foot+dir*1.5f;
                if(draw)MarkEffect(t.shot,shock,center,1.8f,.47f,"FFD693",1-Progress(u,.39f,.69f));
                else Contact(t,f,center,center+up*.55f,.69f);
            }
            break;
        }
    }
}
