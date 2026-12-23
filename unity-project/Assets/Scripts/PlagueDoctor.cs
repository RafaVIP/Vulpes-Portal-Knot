using UnityEngine;

public partial class KnotGame
{
    public const int PlagueWave=1, PlagueVolley=2, PlagueSlash=3;
    const float DoctorRange=8f;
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
    void FightDoctor(Foe f,float dt)
    {
        var target=s.position[0];
        if(party==2 && (s.position[1]-f.pos).sqrMagnitude<(target-f.pos).sqrMagnitude)
            target=s.position[1];
        float range=Vector2.Distance(f.pos,target);
        if(s.arena && !flight && f.cycle==Patrol && range>5.5f) {
            f.pos.x=Mathf.MoveTowards(f.pos.x,target.x,dt*2.1f);
            f.target=target;
        }
        if(!s.arena && range>11 || flight) { Enter(f,Patrol,.6f); return; }
        f.timer-=dt*(s.freeze>0?.55f:1);
        if(f.timer<=0) {
            if(f.cycle==Warning) {
                f.hitMask=0;
                Enter(f,Strike,DoctorDuration(f.attack));
                Tone(.48f);
            } else if(f.cycle==Strike) Enter(f,Recover,1.1f);
            else if(range<=DoctorRange) {
                f.target=target;
                f.attack=DoctorAttack(f.attack,range);
                Enter(f,Warning,f.attack==PlagueSlash?.55f:.92f);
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
        t.body.flipX=right;
        t.body.sprite=enemies[(int)Species.Doctor,active || preparing?f.attack:0];
        t.body.transform.position=f.pos+Vector2.up*(.89f+.045f*Mathf.Sin(s.time*3));
        t.body.color=f.Stunned(s.time)?Ink("FFDB76"):preparing?Color.Lerp(Color.white,Ink("ACFF62"),.55f+.4f*Mathf.Sin(s.time*17)):Color.white;
        float u=DoctorProgress(f);
        for(int j=0;j<t.trail.Length;j++) {
            var orb=t.trail[j];
            orb.enabled=active && f.attack==PlagueVolley && j<3;
            if(!orb.enabled) continue;
            Fly(orb,venom[(EnergyFrame+j)&3],PlagueShot(f,j,u),PlagueShot(f,j,1)-PlagueShot(f,j,0),.91f);
        }
        if(!active || f.attack==PlagueVolley) return;
        bool wave=f.attack==PlagueWave;
        t.shot.enabled=true;
        t.shot.sprite=wave?acidWave[EnergyFrame]:hostileArt[(int)Species.Doctor,EnergyFrame];
        t.shot.color=Color.white;
        t.shot.transform.position=f.pos;
        t.shot.transform.localScale=Vector3.one*(wave?u*10.8f*48/41:5.6f);
        t.shot.transform.rotation=Quaternion.Euler(0,0,wave?u*105:(right?0:180)+(right?1:-1)*Mathf.Lerp(50,-50,u));
    }
}
