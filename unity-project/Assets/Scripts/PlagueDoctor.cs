using UnityEngine;

public partial class KnotGame
{
    public const int PlagueWave=1, PlagueVolley=2, PlagueSlash=3;
    public const int DoctorLife=18;
    const float DoctorRange=8f, DodgeDuration=.32f;
    public static float DoctorHealth(GameState state,int players)
    {
        if(state.levelId!=3 || state.foes==null || state.transition!=0) return 0;
        foreach(var foe in state.foes) {
            if(!foe.doctor || foe.hp<=0) continue;
            for(int i=0;i<players;i++)
                if(state.arena || (state.position[i]-foe.pos).sqrMagnitude<=DoctorRange*DoctorRange)
                    return Mathf.Clamp01((float)foe.hp/EnemyHealth(3,(int)Species.Doctor));
        }
        return 0;
    }
    public static int DoctorAttack(int last,float distance)
    {
        if(distance>5.4f) return PlagueVolley;
        if(distance<=2.15f && last!=PlagueSlash) return PlagueSlash;
        return last==PlagueVolley || last==PlagueSlash ? PlagueWave : PlagueVolley;
    }
    static float DoctorDuration(int attack) => attack==PlagueSlash?.28f:attack==PlagueWave?1.45f:1.6f;
    static float DoctorProgress(Foe f) => Mathf.Clamp01(1-f.timer/DoctorDuration(f.attack));
    public static Vector2 PlagueShot(Foe f,int index,float u)
    {
        Vector2 origin=f.pos+Vector2.up*.65f;
        Vector2 dir=(f.target-origin).normalized;
        return origin+(Vector2)(Quaternion.Euler(0,0,(index-1)*16)*dir)*(u*10);
    }
    public static bool DoctorHit(Foe f,Vector2 p,float u)
    {
        Vector2 d=p-f.pos;
        if(f.attack==PlagueWave) return Mathf.Abs(d.magnitude-u*5.4f)<.32f;
        if(f.attack==PlagueSlash)
            return d.magnitude<2.35f && d.x*Mathf.Sign(f.target.x-f.pos.x)>=0;
        for(int j=0;j<3;j++) if((p-PlagueShot(f,j,u)).sqrMagnitude<.25f) return true;
        return false;
    }
    public static void PursueDoctor(Foe f,Vector2 target,float step)
    {
        // Keep the origin fixed while telegraphing or firing a volley or wave.
        if(f.cycle!=Patrol && f.cycle!=Recover) return;
        f.target=target;
        float side=Mathf.Sign(f.pos.x-target.x);
        const float limit=BridgeWidth/2-1;
        // Retreat between attacks only. Near a wall, change height instead of crossing the player.
        if(f.dodgeLeft<=0 && f.dodgeCooldown<=0 && f.doctorPressure>=4 &&
           Vector2.Distance(f.pos,target)<3f) {
            f.doctorPressure=0;
            f.dodgeCooldown=3f;
            f.dodgeLeft=DodgeDuration;
            f.dodgeEnd=f.pos+Vector2.right*(side*3.5f);
            if(Mathf.Abs(f.dodgeEnd.x)>limit)
                f.dodgeEnd=new Vector2(f.pos.x,target.y<2?4.5f:.85f);
            f.timer=DodgeDuration+.04f;
        }
        if(f.dodgeLeft>0) {
            f.pos=Vector2.Lerp(f.pos,f.dodgeEnd,step/f.dodgeLeft);
            f.dodgeLeft=Mathf.Max(0,f.dodgeLeft-step);
            return;
        }
        var destination=target+new Vector2(side*1.65f,.35f);
        destination.x=Mathf.Clamp(destination.x,-limit,limit);
        destination.y=Mathf.Max(.85f,destination.y);
        f.pos=Vector2.MoveTowards(f.pos,destination,step*4.6f);
    }

    void FightDoctor(Foe f,float dt)
    {
        var target=s.position[0];
        if(party==2 && (s.position[1]-f.pos).sqrMagnitude<(target-f.pos).sqrMagnitude)
            target=s.position[1];
        if(flight || !s.arena && Vector2.Distance(f.pos,target)>11) { Enter(f,Patrol,.6f); return; }
        float step=dt*1.14f;
        f.dodgeCooldown=Mathf.Max(0,f.dodgeCooldown-step);
        if(s.arena) PursueDoctor(f,target,step);
        float range=Vector2.Distance(f.pos,target);
        if(f.dodgeLeft>0) f.timer=f.dodgeLeft+.04f;
        else f.timer-=AttackClock(f,step);
        if(f.timer<=0) {
            if(f.cycle==Warning) {
                f.hitMask=0;
                Enter(f,Strike,DoctorDuration(f.attack));
                Tone(.48f);
            } else if(f.cycle==Strike) Enter(f,Recover,.65f);
            else if(range<=DoctorRange) {
                f.target=target;
                f.attack=DoctorAttack(f.attack,range);
                Enter(f,Warning,f.attack==PlagueSlash?.4f:.65f);
                Tone(.72f);
            }
        }
        for(int i=0;i<party;i++) {
            if(IceDashing(i)) continue;
            var p=bodies[i].position;
            if(f.cycle==Strike && (f.hitMask&(1<<i))==0 && DoctorHit(f,p,DoctorProgress(f))) {
                f.hitMask|=1<<i;
                Damage(i,Mathf.Sign(p.x-f.pos.x));
            }
            BlockContact(i,f.pos);
        }
    }
    void DrawDoctor(Threat t,Foe f)
    {
        bool active=f.cycle==Strike && !f.Stunned(s.time);
        bool preparing=f.cycle==Warning;
        bool right=f.target.x>f.pos.x;
        t.body.color=f.Stunned(s.time)?Ink("FFDB76"):preparing?Color.Lerp(Color.white,Ink("ACFF62"),.55f+.4f*Mathf.Sin(s.time*17)):Color.white;
        float u=DoctorProgress(f);
        PoseBoss(f,t.body.color,preparing,active,u);
        for(int j=0;j<t.trail.Length;j++) {
            var orb=t.trail[j];
            orb.enabled=active && f.attack==PlagueVolley && j<3;
            if(!orb.enabled) continue;
            orb.sortingOrder=8;
            float size=Mathf.SmoothStep(.48f,.91f,u/.28f);
            Fly(orb,venom[(EnergyFrame+j)&3],PlagueShot(f,j,u),PlagueShot(f,j,1)-PlagueShot(f,j,0),size);
        }
        if(!active || f.attack==PlagueVolley) return;
        bool wave=f.attack==PlagueWave;
        t.shot.enabled=true;
        t.shot.sortingOrder=4;
        t.shot.sprite=wave?acidWave[EnergyFrame]:hostileArt[(int)Species.Doctor,EnergyFrame];
        t.shot.color=Color.white;
        t.shot.transform.position=f.pos;
        t.shot.transform.localScale=Vector3.one*(wave?u*10.8f*48/41:5.6f);
        t.shot.transform.rotation=Quaternion.Euler(0,0,wave?u*105:(right?0:180)+(right?1:-1)*Mathf.Lerp(50,-50,u));
    }
}
