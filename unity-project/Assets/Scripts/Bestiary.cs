using UnityEngine;
using System;

// Only the host advances these timers. The guest draws the same wind-up and impact.
[Serializable]
public class Foe
{
    public float hp;
    public float hasteUntil;
    public int cycle, reflectedBy;
    public float timer,impactAt,stunnedUntil;
    public int perch,leapTo;
    public float pursuit,leapAge;
    public Vector2 takeoff;
    public bool Stunned(float now) => now<stunnedUntil-.00001f;
    public Vector2 pos, target, start;
    public bool reflected,doctor,mesifer,memory;
    public int invocation,sealLife,wave;
    public int perchIndex;
    public float perchDamage;
    public Vector2 emberA,emberB;
    public int seedKind;
    public bool Warded => memory && wave==2 || mesifer && (wave==1 || wave==2);
    public int attack,hitMask;
    public float recoveryCap;
    public float doctorPressure;
    public float dodgeCooldown,dodgeLeft;
    public Vector2 dodgeEnd;
    public float nextHeal,collapseAt;
    public bool aggressive;

    public void StartRecovery(float now)
    {
        recoveryCap=Mathf.Max(recoveryCap,hp);
        nextHeal=now+6f;
        aggressive=false;
    }

    public void Regenerate(float now)
    {
        if(hp<=0 || Warded || hp>=recoveryCap || now<nextHeal) return;
        hp=Mathf.Min(recoveryCap,hp+1);
        nextHeal=now+2f;
        aggressive=true;
    }
}

public partial class KnotGame
{
    enum Species { Bat, Boar, Lantern, Wolf, Jelly, Doctor, Messifer }
    const int Patrol=0, Warning=1, Strike=2, Recover=3, Stagger=4;
    static readonly string[] monsters={"Ala umbría","Jabalí volcánico","Farol errante","Lobo de hielo","Medusa abisal","Médico de la peste"};
    static readonly string[] advice={"Picado · Esquiva y pisa al aterrizar","Carga · Salta los colmillos y ataca por detrás",
        "Bola de fuego · Salta o devuelve el proyectil","Salto glacial · Evita su trayectoria y contraataca","Rayo · Esquiva el destello","Evita su guadaña y salta la onda"};
    static readonly string[] decks={"1001","10101","2021102","012210120","33013023130",
        "420142042112421012","03020132402401232140123","4104230143241012432420130","24301243120431420312312240104","41324032410324120341023221104213"};
    public static int EnemyHealth(int level,int type) =>
        type==(int)Species.Doctor?DoctorLife:1+(level-1)/3+(type==(int)Species.Boar || type==(int)Species.Wolf?1:0);
    public static int CreatureHealth(int level,int type,int sheet) =>
        EnemyHealth(level,type)+(sheet==9?2:sheet==2?1:0);
    public static int EnemyDamage(int level) => level>=6?2:1;
    public static float EnemySpeed(int level) => 1f+.05f*(level-1);
    float StrikeDuration(Species kind) => durations[(int)kind]/EnemySpeed(s.levelId);
    public static int EnemyCount(int n)=>decks[n-1].Length;
    public static int Nest(int n,int i)=>AtlasPlan.Load(n).nests[i];
    public static int EnemyType(int n,int i)=>decks[n-1][i]-'0';
    public static float WarningSeconds(int n)=>1.42f-.08f*(n-1);
    static readonly float[] durations={.62f,.58f,1.65f,.83f,.42f};
    readonly Sprite[,] enemies=new Sprite[6,4];
    sealed class Threat
    {
        public Species kind;
        public CreatureSheet sheet;
        public float offset;
        public int index,nest;
        public SpriteRenderer body,aim,shot,aura;
        public PoseMesh rig;
        public float charge,thrust,rest,clock;
        public SpriteRenderer[] trail=new SpriteRenderer[9];
    }
    Threat[] pack=Array.Empty<Threat>();
    void LoadMonsters()
    {
        for(int k=0;k<6;k++) {
            var tex=Resources.Load<Texture2D>("Enemy"+k);
            int z=tex.width/2;
            for(int j=0;j<4;j++) enemies[k,j]=Sprite.Create(tex,new Rect(j%2*z,(1-j/2)*z,z,z),
                Vector2.one*.5f,z,0,SpriteMeshType.FullRect);
        }
    }
    Vector2 Perch(Threat t)
    {
        if(t.sheet!=null) return Base(t.index)+new Vector2(t.offset,t.sheet.Lift);
        float lift=t.kind switch {Species.Bat=>2.45f,Species.Lantern=>1.85f,Species.Jelly=>2.8f,_=>.63f};
        return (Vector2)surfaces[t.index].root.position+Vector2.up*lift;
    }
    public static int RoomEnemyCount(GameState state) => state.bonus>0?0:state.arena?(state.levelId is 7 or 10?3:1):EnemyCount(state.levelId);
    void SpawnMonsters()
    {
        int count=RoomEnemyCount(s);
        if(count>0 && (s.arena || plan?.creatures==null) && !enemies[0,0]) LoadMonsters();
        pack=new Threat[count];
        if(count==0) return;
        // New nests are appended. A save from an earlier roster keeps its defeated foes.
        int existing=s.foes?.Length??0;
        if(existing!=count) {
            if(s.arena && !(Grove && existing==1) || existing>count) existing=0;
            if(existing==0) s.foes=new Foe[count];
            else Array.Resize(ref s.foes,count);
        }
        for(int j=0;j<count;j++) {
            bool create=j>=existing;
            var t=pack[j]=new Threat{kind=Cathedral?(j==0?Species.Messifer:j==1?Species.Bat:Species.Wolf):s.arena?Species.Doctor:(Species)EnemyType(s.levelId,j),index=s.arena?0:Nest(s.levelId,j)};
            if(Grove && j>0) {
                t.kind=Species.Bat;
                t.sheet=LoadCreature(!create && s.foes[j].seedKind is 12 or 14 or 15?s.foes[j].seedKind:12);
                t.offset=create?0:s.foes[j].takeoff.x;
            }
            if(!s.arena && plan?.creatures!=null){
                t.sheet=LoadCreature(plan.creatures[j]);
                t.offset=plan.NestOffset(j);
            }
            t.nest=j;
            var home=Cathedral?new Vector2(1,.95f):t.kind==Species.Doctor?new Vector2(1.4f,.85f):Perch(t);
            float size=t.kind==Species.Doctor?3.8f:t.kind==Species.Wolf?2f:t.kind==Species.Boar?1.85f:1.65f;
            t.body=Shape(t.sheet!=null?t.sheet.name:Cathedral && j==0?"Messifer":monsters[(int)t.kind],home,size,size,"FFFFFF",t.sheet!=null?4:5);
            if(t.sheet==null && (!s.arena || j!=0)) PrepareFoe(t,j);
            t.aim=Shape("Trayectoria",home,1,.055f,"FFCC80",4);
            t.shot=Shape("Fuego",home,.52f,.52f,"FF773D",6);
            for(int k=0;k<t.trail.Length;k++) t.trail[k]=Shape("Estela",home,1,1,"FFFFFF",5);
            if(t.sheet!=null) t.aura=Shape("Bendición del tambor",home,1,1,"FFFFFF",4);
            if(create) s.foes[j]=new Foe{pos=home,hp=Cathedral?MesiferLife(party):CreatureHealth(s.levelId,(int)t.kind,t.sheet?.id??-1),timer=t.sheet==null?1+j%4*.37f:.12f+j%4*.055f};

            if(Cathedral && create) {
                if(j==0) {
                    s.foes[j].mesifer=true;
                    s.foes[j].sealLife=MesiferLife(party)/3;
                } else s.foes[j]=new Foe();
            }
            if(Grove) {
                if(j==0) {
                    var boss=s.foes[0];
                    boss.memory=true;
                    boss.sealLife=MemoryLife/2;
                    if(create) boss.hp=MemoryLife;
                } else if(create) s.foes[j]=new Foe();
            }
            if(s.arena && !Grove && j==0) RigBoss(t);
            if(t.kind==Species.Doctor && !Grove) s.foes[j].doctor=true;
        }
        if(existing==0 && plan!=null && !s.arena) {
            for(int j=0;j<count;j++) {
                if(pack[j].sheet?.id!=21) continue;
                int allies=0;
                for(int k=0;k<count;k++)
                    if(pack[k].sheet?.id!=21 && s.foes[k].hp>0 &&
                       Vector2.Distance(s.foes[j].pos,s.foes[k].pos)<=DrumRange) allies++;
                if(allies<2) s.foes[j].hp=0;
            }
        }
    }
    static void Enter(Foe f,int action,float seconds) { f.cycle=action; f.timer=seconds; }
    public static void InterruptAttack(Foe f) => Enter(f,Recover,.5f);
    void Wound(Foe f,float amount,int attacker)
    {
        if(f.mesifer && (f.cycle==Airborne || f.cycle==Descending)) return;
        if(!s.DamageFoe(f,amount,attacker)) return;
        if(StartCollapse(f,party,s.weatherTime)) {
            Tone(.43f);
            if(!f.Warded) LeavePerch(f);
        } else if(f.mesifer && !f.Warded && f.hp>0) {
            f.perchDamage+=amount;
            if(f.perchDamage>=PerchLimit(party)) LeavePerch(f);
        }
        if(f.mesifer) f.impactAt=s.weatherTime;
        // No hit-stagger: a damaged foe keeps its cycle instead of freezing.
        if(f.hp==0){
            int i=Array.IndexOf(s.foes,f);
            if(i>=0 && i<pack.Length && pack[i].sheet?.id==36){
                f.start=f.pos;f.hitMask=0;f.reflected=false;
                Enter(f,Strike,pack[i].sheet.strike);
            }
            Tone(1.7f);
        }
        else Tone(.75f);
    }
    void Damage(int i,float side,int damage=1)
    {
        if(!HitPlayer(i,1.15f,damage)) return;
        bodies[i].linearVelocity=new Vector2(side*3.6f,4);
        if(s.wingOwner==i) s.wingLeft=0;
        coast[i]=iceBurst[i]=0;
        dash[i]=.15f;
        Tone(.44f);
    }
    static Vector2 Shot(Foe f,float u)
    {
        var p=Vector2.Lerp(f.start,f.target,u);
        return f.reflected?p:p+Vector2.up*(1.1f*4*u*(1-u));
    }
    static float SegmentDistance(Vector2 p,Vector2 a,Vector2 b)
    {
        Vector2 d=b-a;
        return Vector2.Distance(p,a+d*Mathf.Clamp01(Vector2.Dot(p-a,d)/Mathf.Max(.001f,d.sqrMagnitude)));
    }
    // Resolve overlap even during hit protection so holding forward cannot
    // carry the player through a patrolling or recovering monster.
    public static float ContactPush(Vector2 delta)
    {
        const float radius=.9f;
        if(delta.sqrMagnitude>=radius*radius) return 0;
        float limit=Mathf.Sqrt(radius*radius-delta.y*delta.y);
        return Mathf.Sign(delta.x)*limit-delta.x;
    }
    // Shorten idle and wind-up time only. Preserve hit windows, movement and stun.
    public static float AttackClock(Foe f,float step) =>
        f.cycle!=Patrol && f.cycle!=Warning && f.cycle!=Recover ? step :
        f.doctor && f.hp<DoctorLife/2 ? step*(f.aggressive?1.5f:1.3f) :
        f.aggressive ? step*1.25f : step;

    void BlockContact(int i,Vector2 enemy,bool harmful=true)
    {
        var body=bodies[i];
        float push=ContactPush(body.position-enemy);
        if(push==0 || flight) return;
        float side=Mathf.Sign(push);
        body.position=s.position[i]=body.position+Vector2.right*push;
        var v=body.linearVelocity;
        if(v.x*side<0) body.linearVelocity=new Vector2(0,v.y);
        if(harmful) Damage(i,side,EnemyDamage(s.levelId));
        s.velocity[i]=body.linearVelocity;
    }
    void Fight(float dt)
    {
        MoveShots(dt);
        int active=0;
        foreach(var f in s.foes) if(f.hp>0 && (f.cycle==Warning || f.cycle==Strike)) active++;
        for(int j=0;j<pack.Length;j++) {
            var t=pack[j]; var f=s.foes[j];
            if(f.hp==0) {
                if(t.sheet?.id==36 && f.timer>0 && f.cycle==Strike){
                    f.timer=Mathf.Max(0,f.timer-dt);
                    Pattern(t,f,ActionTime(t,f),false);
                    if(f.timer<=0)Enter(f,Recover,0);
                }
                continue;
            }
            f.Regenerate(s.time);
            if(f.Stunned(s.time)) {
                for(int i=0;i<party;i++)
                    if(!IceDashing(i)) BlockContact(i,f.pos,false);
                continue;
            }
            if(f.mesifer) { FightMesifer(f,dt); continue; }
            if(Cathedral) { HuntSummon(f,j,dt); continue; }
            if(f.memory) { FightMemory(f,dt); continue; }
            if(f.doctor) { FightDoctor(f,dt); continue; }
            if(t.sheet!=null) { AdvanceCreature(t,f,dt,ref active); continue; }
            Vector2 home=Perch(t);
            int who=party==2 && (home-s.position[1]).sqrMagnitude<(home-s.position[0]).sqrMagnitude?1:0;
            Vector2 target=s.position[who];
            float range=Vector2.Distance(home,target);
            if(range>17) { f.pos=home; Enter(f,Patrol,.8f); continue; }
            float step=dt;
            f.timer-=AttackClock(f,step);
            float duration=StrikeDuration(t.kind);
            if(f.cycle==Patrol) {
                f.pos=home+new Vector2(.7f*Mathf.Sin(s.foeTime*EnemySpeed(s.levelId)*1.8f+j),
                    t.kind==Species.Boar || t.kind==Species.Wolf?0:.35f*Mathf.Sin(s.foeTime*EnemySpeed(s.levelId)*3+j));
                if(f.timer<=0 && range<7 && active<1+(s.levelId>=4?1:0)+(s.levelId>=8?1:0) &&
                    !flight && (t.kind!=Species.Boar || Mathf.Abs(home.y-target.y)<1.3f)) {
                    f.start=f.pos;
                    f.target=target;
                    float dir=Mathf.Sign(target.x-home.x);
                    if(t.kind==Species.Boar) f.target=new Vector2(home.x+dir*5.6f,home.y);
                    if(t.kind==Species.Jelly) f.target=f.start+(target-f.start).normalized*11;
                    f.reflected=false;
                    Enter(f,Warning,WarningSeconds(s.levelId)); active++;
                    if(range<5) Tone(.66f);
                }
            } else if(f.cycle==Warning) {
                if(f.timer<=0) Enter(f,Strike,duration);
            } else if(f.cycle==Strike) {
                float u=Mathf.Clamp01(1-f.timer/duration);
                if(t.kind==Species.Bat || t.kind==Species.Boar) f.pos=Vector2.Lerp(f.start,f.target,u);
                if(t.kind==Species.Wolf) f.pos=Vector2.Lerp(f.start,f.target,u)+Vector2.up*(8*u*(1-u));
                if(f.timer<=0) {
                    if(f.reflected) { Wound(f,2,f.reflectedBy); f.impactAt=s.time; continue; }
                    Enter(f,Recover,1.8f-.08f*s.levelId);
                }
            } else {
                if(f.timer<.6f) f.pos=Vector2.MoveTowards(f.pos,home,16*EnemySpeed(s.levelId)*step);
                if(f.timer<=0) Enter(f,Patrol,1.9f-.12f*s.levelId);
            }
            for(int i=0;i<party && f.hp>0;i++) {
                // Estela is an evade. Skip contact damage, stomps, reflection and pushback.
                if(IceDashing(i)) continue;
                var p=bodies[i].position;
                bool stomp=bodies[i].linearVelocity.y< -1.5f && p.y>f.pos.y+.18f;
                bool armored=t.kind==Species.Boar && f.cycle!=Recover && f.cycle!=Stagger &&
                    Mathf.Sign(p.x-f.pos.x)==Mathf.Sign(f.target.x-f.pos.x);
                if(f.cycle!=Stagger && Vector2.Distance(p,f.pos)<.99f &&
                    (stomp || (s.flash[i]>0 && s.arts[Hero(i)].left<=0 && !armored))) {
                    if(stomp){
                        // Stomp bounces the hero off the foe without wounding it.
                        bodies[i].linearVelocity=new Vector2(bodies[i].linearVelocity.x,9);
                    } else {
                        Wound(f,s.AttackDamage(Hero(i),1),Hero(i));
                    }
                    break;
                }
                if(f.cycle!=Strike) {
                    BlockContact(i,f.pos);
                    continue;
                }
                float u=Mathf.Clamp01(1-f.timer/duration);
                if(t.kind==Species.Lantern && f.reflected) { BlockContact(i,f.pos); continue; }
                float distance=t.kind switch {
                    Species.Lantern=>Vector2.Distance(p,Shot(f,u)),
                    Species.Jelly=>SegmentDistance(p,f.start,f.target),
                    _=>Vector2.Distance(p,f.pos)
                };
                if(s.reflect>0 && distance<1.45f) {
                    if(t.kind==Species.Lantern) {
                        f.start=Shot(f,u); f.target=f.pos; f.timer=duration; f.reflected=true; f.reflectedBy=Hero(i); Tone(1.46f);
                    } else Wound(f,1,Hero(i));
                    break;
                }
                BlockContact(i,f.pos);
                if(distance<(t.kind==Species.Jelly?.52f:.71f))
                    Damage(i,Mathf.Sign(p.x-f.start.x),EnemyDamage(s.levelId));
            }
        }
    }
    void DrawMonsters()
    {
        if(s.foes==null || s.foes.Length!=pack.Length) return;
        DrawShots();
        for(int j=0;j<pack.Length;j++) {
            var t=pack[j]; var f=s.foes[j];
            t.body.enabled=f.hp>0 && f.memory;
            if(t.rig!=null && f.hp<=0) t.rig.actor.enabled=false;
            t.aim.enabled=t.shot.enabled=false;
            if(Grove && j>0 && f.seedKind is 12 or 14 or 15) t.sheet=LoadCreature(f.seedKind);
            if(t.sheet!=null) { DrawCreature(t,f); continue; }
            if(f.memory) { DrawMemory(t,f); continue; }
            if(f.mesifer) { DrawMesifer(t,f); continue; }
            if(f.doctor) rigRoot.gameObject.SetActive(f.hp>0);
            bool burst=f.impactAt>0 && s.time-f.impactAt<.4f;
            if(f.hp<=0 && !burst) { foreach(var part in t.trail) part.enabled=false; continue; }
            if(t.kind==Species.Doctor) { DrawDoctor(t,f); continue; }
            if(f.hp>0) AnimateFoe(t,f,j);
            if(burst || f.reflected && f.cycle==Strike) {
                float u=1-Mathf.Clamp01(f.timer/StrikeDuration(t.kind));
                DrawReturn(t,f.start,f.target,burst?f.target:Shot(f,u),u,burst?s.time-f.impactAt:-1);
            } else AttackFX(t,f);
        }
    }
}
