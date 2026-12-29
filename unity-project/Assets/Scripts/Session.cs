using System;
using UnityEngine;

public interface IPlayerInputSource
{
    bool TryRead(int playerId, uint tick, out InputFrame frame);
}
public interface IGameStateReceiver { void Receive(GameState state); }

[Serializable]
public struct InputFrame
{
    public int playerId, pressed, held;
    public uint tick;
    public Vector2 move, aim;
}

public readonly struct HeroStats
{
    public readonly int hearts, damage;
    public readonly float speedFactor, jumpFactor, reach;
    public const float DashSpeed=15f, DashSeconds=.2f, DashCooldown=.5f;
    public const float WingJump=.2f, GlideSeconds=1f, GlideCooldown=4f;
    public const float CoastSeconds=.16f;
    // Signed remaining coast time. Releasing or reversing cancels it permanently.
    public static float Coast(ref float remaining,float axis,float dt)
    {
        if(remaining*axis<=0 || Mathf.Abs(axis)<.1f) { remaining=0; return 0; }
        float extra=axis*4.5f*Mathf.Abs(remaining)/CoastSeconds;
        remaining=Mathf.MoveTowards(remaining,0,dt);
        return extra;
    }
    public static float SkillCooldown(int hero,int slot,float standard) => (hero,slot) switch {
        (2,1)=>DashCooldown,
        (2,2)=>GlideCooldown,
        (1,1)=>3f,
        (1,3)=>GameState.RageCooldown,
        _=>standard
    };
    public static float DashVelocity(float horizontal,float facing) =>
        DashSpeed*Mathf.Sign(Mathf.Abs(horizontal)>.1f?horizontal:facing);
    public const float IceSpeed=13f, IceLifetime=.94f;
    HeroStats(int hearts,int damage,float speedFactor,float jumpFactor,float reach)
    {
        this.hearts=hearts;
        this.damage=damage;
        this.speedFactor=speedFactor;
        this.jumpFactor=jumpFactor;
        this.reach=reach;
    }
    public static HeroStats For(int hero) => hero switch {
        0 => new HeroStats(3,1,1.2f,1.05f,2.05f),
        1 => new HeroStats(5,2,1f,1f,2.45f),
        2 => new HeroStats(3,1,.525f,1.1f,IceSpeed*IceLifetime),
        _ => throw new ArgumentOutOfRangeException(nameof(hero))
    };
}

[Serializable]
public class GameState
{
    [Serializable] public class Missile {
        public int source,kind;
        public Vector2 point,speed;
        public float spin;
    }
    public System.Collections.Generic.List<Missile> missiles=new();
    public LastPursuit chase=new LastPursuit();

    public const float RageDuration=5f, NoseRub=.6f, RageCooldown=10f;
    public float wingLeft;
    public int wingOwner;
    public bool Gliding(int player) => player==wingOwner && wingLeft>0 && wingLeft<=HeroStats.GlideSeconds;
    public void TickWings(float dt)
    {
        wingLeft=Mathf.Max(0,wingLeft-dt);
        if(Mathf.Abs(wingLeft-HeroStats.GlideSeconds)<.0001f) wingLeft=HeroStats.GlideSeconds;
        if(wingLeft<.0001f) wingLeft=0;
    }
    public const float RageBonus=2f, BonusNotice=.88f;
    public float rageLeft,rubLeft,bonusNotice,rageDelay;
    public int rubyGuards,jadeGuards,jadeHalves,tonicCharges;
    public float tonicLeft,tonicLift;
    public bool halfHealed;
    public void UseTonic()
    {
        if(tonicCharges<=0 || tonicLeft>0) return;
        int missing=Mathf.Max(0,wounds[1]*2-(halfHealed?1:0)-tonicCharges);
        wounds[1]=(missing+1)/2;
        halfHealed=(missing&1)!=0;
        tonicLift=Mathf.Min(.25f,.10f+.035f*tonicCharges);
        tonicLeft=3;
        tonicCharges=0;
    }
    public float JumpBonus(int hero) => hero==1 && tonicLeft>0?1+tonicLift:1;
    public bool WindingUp => rubLeft>0;
    public void StartRage()
    {
        rubLeft=NoseRub;
        rageLeft=bonusNotice=0;
    }
    public void ClearRage() { rubLeft=rageLeft=bonusNotice=0; rubyGuards=0; }
    public bool DamageFoe(Foe foe,float amount,int attacker)
    {
        if(foe.hp<=0 || amount<=0 || foe.Warded) return false;
        foe.StartRecovery(time);
        if(foe.memory && foe.wave==0 && foe.sealLife>0 && foe.hp-amount<=foe.sealLife) {
            foe.hp=foe.recoveryCap=foe.sealLife;
            foe.wave=1;
            foe.invocation=0;
            foe.stunnedUntil=0;
            foe.timer=0;
            foe.cycle=0;
            foe.pos.y=.85f;
            CallGuardians();
            return true;
        }
        if(foe.mesifer && foe.wave==0 && foe.sealLife>0 && foe.hp-amount<=foe.sealLife) {
            foe.hp=foe.sealLife;
            foe.recoveryCap=foe.sealLife;
            foe.wave=1;
            foe.stunnedUntil=0;
            foe.timer=0;
            foe.cycle=0;
            foe.start=foe.pos;
            RaiseWave();
            return true;
        }
        foe.hp=Mathf.Max(0,foe.hp-amount);
        if(foe.memory && foe.wave!=0) foe.recoveryCap=foe.sealLife;
        if(foe.memory && foe.hp==0) {
            foe.collapseAt=weatherTime;
            missiles.Clear();
        }
        if(foe.seedKind!=0 && foe.hp==0 && foes[1].hp<=0 && foes[2].hp<=0)
            foes[0].wave=1;
        if(foe.doctor) foe.doctorPressure+=amount;
        if(foe.hp==0 && attacker==1) {
            tonicCharges++;
            if(!Enraged(1)) jadeHalves++;
        }
        if(foe.hp==0 && Enraged(attacker)) {
            rageLeft+=RageBonus;
            bonusNotice=BonusNotice;
        }
        return true;
    }
    public bool Enraged(int hero) => hero==1 && rageLeft>0 && !WindingUp;
    public float SpeedFactor(int hero) => HeroStats.For(hero).speedFactor*(Enraged(hero)?1.5f:1)*((elixirs&Elixir.Motion)!=0?1.1f:1);
    public float AttackDamage(int hero,int amount) => Enraged(hero)?amount+.5f:amount;
    public void TickRage(float dt)
    {
        tonicLeft=Mathf.Max(0,tonicLeft-dt);
        rageDelay=Mathf.Max(0,rageDelay-dt);
        bonusNotice=Mathf.Max(0,bonusNotice-dt);
        if(WindingUp) {
            rubLeft-=dt;
            if(rubLeft>.0001f) return;
            dt=Mathf.Max(0,-rubLeft);
            rubLeft=0;
            rageLeft=RageDuration;
            jadeGuards+=jadeHalves/2;
            jadeHalves%=2;
            rubyGuards=2;
        }
        if(rageLeft<=0) return;
        rageLeft=Mathf.Max(0,rageLeft-dt);
        if(rageLeft<.0001f) { rageLeft=0; rubyGuards=0; rageDelay=RageCooldown; }
    }
    // Indexed by hero, independent of roster order and player slot.
    [Flags] public enum Elixir { Vitality=1, Motion=2, Rhythm=4 }
    public Elixir elixirs;
    public int HeartCapacity(int hero) => MaxHearts(hero)+((elixirs&Elixir.Vitality)!=0?1:0);
    public float AttackRate => (elixirs&Elixir.Rhythm)!=0?1.1f:1;
    public int[] wounds=new int[3];
    public static int MaxHearts(int hero) => HeroStats.For(hero).hearts;
    public float Hearts(int hero) => HeartCapacity(hero)-wounds[hero]+(hero==1 && halfHealed?.5f:0);
    public bool TakeHit(int hero,int damage=1)
    {
        if(Enraged(hero) && rubyGuards>0) { rubyGuards--; return false; }
        if(hero==1 && jadeGuards>0) { jadeGuards--; return false; }
        if(shield) { shield=false; return false; }
        if(Hearts(hero)<=0) return false;
        if(hero==1 && damage>=Hearts(hero)) halfHealed=false;
        wounds[hero]=Mathf.Min(HeartCapacity(hero),wounds[hero]+damage);
        return true;
    }
    public float[] flash=new float[2];
    public Vector2 sight,rayFrom,rayTo,castAxis;
    public float linkPoseLeft,castSide;
    public int castOwner,castSlot;
    public int[] floorId=new int[2];
    public float[] offset=new float[2];
    public int nextLink,transition,victim;
    public bool PlacePortal(int floor,float x)
    {
        if(portalDelay>0 || floor<=0) return false;
        int slot=nextLink;
        if(slot==0) {
            // Starting a fresh pair retires any unused exit from the previous pair.
            floorId[1]=0;
            offset[1]=0;
        }
        floorId[slot]=floor;
        offset[slot]=x;
        nextLink=1-slot;
        if(slot==1) portalDelay=portalProtection=Rules.PortalCooldown;
        return true;
    }
    public void ConsumePortalPair()
    {
        floorId[0]=floorId[1]=0;
        offset[0]=offset[1]=0;
        nextLink=0;
        portalProtection=Rules.PortalCooldown;
    }
    public float rayLife,elapsed,injury,fadeIn;
    public CombatArt[] arts=CombatArt.Empty();
    public Vector2 icePos,iceDir;
    public int openWalls;
    public float iceLife,portalDelay,portalProtection,weatherTime;
    public Vector2 portal;
    public Vector2 bolt,boltVelocity,returnOrigin;
    public bool returning;
    public float mirror,projectileLife,stun,foeTime;
    public float clearMist, reflect, echo;
    public bool attached;
    public uint tick;
    public Foe[] foes;
    void RaiseWave()
    {
        for(int j=1;j<=2;j++) {
            var pos=new Vector2((j==1?-1:1)*7.4f,j==1?3.1f:2.15f);
            foes[j]=new Foe{pos=pos,start=pos,target=Vector2.zero,hp=KnotGame.SummonLife(foes[0].wave),timer=.8f+j*.28f};
        }
    }
    public void CallGuardians()
    {
        var boss=foes[0];
        if(!boss.memory || boss.wave!=1 || boss.hp<=0) return;
        boss.wave=2;
        boss.attack=4;
        boss.start=boss.target=boss.pos;
        boss.cycle=0;
        boss.timer=1.25f;
        boss.invocation=0;
        for(int i=1;i<=2;i++) {
            int kind=((boss.perchIndex+i-1)%3) switch {0=>12,1=>14,_=>15};
            // Root each plant on its half of the bridge, clear of both players.
            Vector2 bed=default;
            float best=-1;
            for(int j=0;j<3;j++) {
                var candidate=new Vector2((i==1?-1:1)*(2+j*2.8f),1.46f*.47f);
                float room=Mathf.Min(Vector2.Distance(candidate,position[0]),Vector2.Distance(candidate,position[1]));
                float score=Mathf.Min(room,2.5f)+(.5f-Mathf.Abs(j-1))*.2f;
                if(score>best) { best=score; bed=candidate; }
            }
            foes[i]=new Foe{seedKind=kind,hp=KnotGame.CreatureHealth(7,0,kind),
                pos=bed,takeoff=bed,timer=.7f+i*.28f};
        }
        boss.perchIndex++;
    }
    public void AdvanceWave()
    {
        var boss=foes[0];
        if(!boss.mesifer || !boss.Warded || foes[1].hp>0 || foes[2].hp>0) return;
        if(++boss.wave==2) RaiseWave();
        else KnotGame.BreakSeal(boss);
    }
    // Keep the original pickup mask so existing saves retain their collected items.
    public int shards, rests;
    public bool CollectHeart(int index,int hero)
    {
        int bit=1<<index;
        if((shards&bit)!=0 || wounds[hero]<=0) return false;
        wounds[hero]--;
        if(hero==1 && wounds[hero]==0) halfHealed=false;
        shards|=bit;
        return true;
    }
    public int levelId = 1, nodes, phase, hits, rewards, roster, votes;
    public bool arena;
    public bool shield, collected, checkpoint, arches, campaignComplete;
    public float descentStart=-1,exitLiftStart=-1;
    public float integrity = 100, bonus, time, railTime, freeze;
    public Vector2[] position = { new(-1,1), new(1,1) };
    public Vector2[] velocity = new Vector2[2];
    public Vector2 lastLeap;
    public float[] cooldown = new float[8];
    public GameState Copy() => JsonUtility.FromJson<GameState>(JsonUtility.ToJson(this));
}

[Serializable]
public class SavePoint
{
    public int schemaVersion = 1;
    public GameState snapshot;
    public SavePoint(GameState state)
    {
        snapshot = state.Copy();
        snapshot.missiles?.Clear();
        snapshot.tick = 0;
        snapshot.ClearRage();
        snapshot.wingLeft=0;
        snapshot.arts=CombatArt.Empty();
        snapshot.iceLife=snapshot.portalDelay=snapshot.portalProtection=0;
        snapshot.floorId=new int[2]; snapshot.offset=new float[2];
        snapshot.nextLink=snapshot.transition=0;
        snapshot.linkPoseLeft=snapshot.fadeIn=snapshot.injury=snapshot.rayLife=snapshot.elapsed=0;
        snapshot.mirror=snapshot.projectileLife=snapshot.stun=0; snapshot.returning=false;
        snapshot.flash=new float[2];
        snapshot.reflect=snapshot.clearMist=snapshot.echo=snapshot.freeze=0;
        snapshot.tonicLeft=0;
        snapshot.attached=false;
        snapshot.votes = 0;
        snapshot.velocity = new Vector2[2];
        snapshot.cooldown = new float[8];
    }
    public static SavePoint Read(string json)
    {
        if (string.IsNullOrEmpty(json)) return null;
        try {
            var save = JsonUtility.FromJson<SavePoint>(json);
            var s = save?.snapshot;
            if (s == null || save.schemaVersion != 1 || s.levelId < 1 || s.levelId > 10 ||
                s.position?.Length != 2 || s.velocity?.Length != 2 || s.cooldown?.Length != 8 ||
                s.phase < 0 || s.phase > 6 || s.roster < 0 || s.roster > 5 || s.nodes < 0 || s.nodes > Rules.Mask(s.levelId) ||
                s.bonus != 0 || !(s.integrity > 0 && s.integrity <= 100)) return null;
            s.chase??=new LastPursuit();
            if(s.chase.stage!=0 && !s.campaignComplete) {
                if(!s.arena || s.levelId!=10 || !Rules.ExitOpen(s)) return null;
                s.chase=new LastPursuit();
                s.chase.StartRun(Rules.Hero(s.roster,0),Rules.Hero(s.roster,1));
            }
            // Saves from before individual health have no wounds.
            if(s.levelId==10 && !s.arena) s.phase=0;
            if(s.arena && !Rules.HasArena(s.levelId)) return null;
            if(s.wounds==null) s.wounds=new int[3];
            if(s.wounds.Length!=3) return null;
            for(int h=0;h<3;h++) if(s.wounds[h]<0 || s.Hearts(h)<=0) return null;
            if(s.foes!=null && Array.Exists(s.foes,f=>f==null)) return null;
            s.ClearRage(); s.linkPoseLeft=s.rayLife=0; s.wingLeft=0; s.arts=CombatArt.Empty(); s.iceLife=s.portalDelay=s.portalProtection=0;
            s.floorId=new int[2]; s.offset=new float[2]; s.nextLink=s.transition=0;
            if(s.flash?.Length!=2) s.flash=new float[2];
            foreach (var pos in s.position) if (!(pos.sqrMagnitude < 40000)) return null;
            return save;
        } catch (ArgumentException) { return null; }
    }
}

public static class Rules
{
    public const float PortalCooldown=2f;
    public static float TickPortal(float remaining,float dt) => remaining<=dt+.00001f?0:remaining-dt;
    public static bool OverLimit(float distance,float radius,float portalDelay)
        => portalDelay<=0 && distance>radius;
    public static int Slots(int n) => n >= 8 ? 4 : n >= 6 ? 3 : n >= 3 ? 2 : 1;
    public static bool HasArena(int level) => level==3 || level==7 || level==10;
    public static bool ExitOpen(GameState state) => state.arena
        ? HasArena(state.levelId) && state.foes?.Length==KnotGame.RoomEnemyCount(state) && (state.levelId==10 ? state.foes[0].mesifer && state.foes[0].wave==3 : state.levelId==7?state.foes[0].memory:state.foes[0].doctor) && state.foes[0].hp==0
        : state.bonus>0 || state.nodes==Mask(state.levelId);
    public static GameState ArenaStart(GameState route) => new GameState {
        arena=true,levelId=route.levelId,nodes=Mask(route.levelId),roster=route.roster,
        arches=route.arches,rewards=route.rewards,elixirs=route.elixirs,shield=route.shield,
        jadeGuards=route.jadeGuards,jadeHalves=route.jadeHalves,tonicCharges=route.tonicCharges,
        rageDelay=route.rageLeft>0?GameState.RageCooldown:route.rageDelay,
        position=new[]{new Vector2(-6,.6f),new Vector2(-4.5f,.6f)}
    };
    public static int Mask(int n) => n switch {4 or 6 or 7 or 8 => 7, 9 => 15, _ => 3};
    public static int Tension(float d, Tuning t) => d > t.radius ? 3 : d >= t.warning ? 2 : d >= t.tension ? 1 : 0;
    public static int Hero(int roster,int i) {
        if(roster>=3) i=1-i;
        return roster%3==i+1?2:i;
    }
    public static int Pair(int first,int second) {
        for(int r=0;r<6;r++) if(Hero(r,0)==first && Hero(r,1)==second) return r;
        throw new ArgumentException("Se necesitan dos personajes diferentes");
    }
    // Solo players cycle heroes directly and skip the two altar votes.
    public static void BossHit(GameState s,bool solo,int hero,int slot)
    {
        switch(s.phase) {
            case 1:
                if(hero==0 && slot==0) s.hits|=1;
                if(hero==1 && slot==1) s.hits|=2;
                if(s.hits==3) { s.phase=2; s.hits=0; }
                break;
            case 2:
                if(hero==0 && slot==0) s.phase=solo?4:3;
                break;
            case 4:
                if(slot==1 && hero!=0) s.hits|=hero==2?1:2;
                if(s.hits==3) s.phase=solo?6:5;
                break;
            case 6:
                if(hero==0 && slot==2) s.mirror=1.4f;
                break;
        }
    }

    public static void Vote(GameState s, int i)
    {
        if (s.levelId < 2) return;
        s.votes |= 1 << i;
        if (s.votes != 3) return;
        s.votes = 0;
        s.roster = (s.roster + 1) % 3 + (s.roster>=3?3:0);
    }
}
