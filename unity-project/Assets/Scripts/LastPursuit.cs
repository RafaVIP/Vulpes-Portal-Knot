using UnityEngine;

// Fixed-step side view. Coordinates are in design pixels above the nave floor.
[System.Serializable]
public class LastPursuit
{
    public const int Intro=1, Running=2, Burned=3, Taken=4;
    public const float Altar=19500, Rift=410, Tunnel=128;
    public int stage,broken,slain;
    public float age,clock,fire=-380;
    public float[] fall=new float[32];
    public float[] hunt=new float[Foes.Length], alert=new float[Foes.Length];
    public bool[] facingRight=new bool[Foes.Length];
    public int players=1;
    [System.Serializable]
    public class Runner {
        public float x,y,vy,dash,slash,warp,buffer,grace,change,origin;
        public int hero,ride=-1;
        public bool up,ground=true,done;
    }
    public Runner[] team={new Runner(),new Runner()};
    // Gold thresholds connect wings. They never change a runner's hero.
    public static readonly int[] Thresholds={6100,12500};
    public static int Wing(float x)=>x<Thresholds[0]?0:x<Thresholds[1]?1:2;
    public static readonly int[] Gates={
        980,2490,3010,4050,4930,5460,
        6740,7060,8020,9600,10150,11000,11330,
        13050,13740,14420,15550,15880,17020,17480};
    public static readonly int[] Keys={
        0,2,1,0,2,1,
        2,2,0,1,0,2,2,
        1,0,0,2,2,1,2};
    public static bool Flame(int j)=>j==4 || j==11 || j==17 || j==19;
    public static readonly int[] Spikes={380,3350,4760,7660,15200,17250,18980};
    public static readonly int[] Saws={3620,7390,17850};
    public static readonly int[] Foes={700,3900,5310,6510,7890,10860,12440,12870};
    public static readonly int[] Pits={1570,8600,11670,16280,18070};
    public static readonly int[][] Heights={
        new[]{60,129,74},new[]{72,146,205,117},
        new[]{64,110},new[]{76,148,98},new[]{70,138,204}};
    public static float Landing(int j,int k)=>Pits[j]+110+190*k;
    public static readonly int[] Casters={515,5985,10085,13535,15335};
    public const float AimTime=.32f;
    public float[] volley=new float[Casters.Length];
    public static readonly int[] Rams={180,3190,5630,13220,15010};
    public static float RamTip(int j,float time) {
        float wave=Mathf.Sin(3.8f*time+j*2.4f);
        return 18+202*Mathf.SmoothStep(0,1,(wave+.84f)*1.23f);
    }
    public static float DeckX(int j,int k,float t)=>Landing(j,k)+18*Mathf.Sin(t*2.4f+j+k);
    public static float DeckY(int j,int k,float t)=>Heights[j][k]+(k==0?8:14)*Mathf.Sin(2*t+j+k*.38f);
    public static Vector2 Orb(int j,float age) {
        float t=Mathf.Max(0,age-AimTime);
        return new Vector2(Casters[j]-310*t,32+152*(1-Mathf.SmoothStep(0,1,t/.36f)));
    }
    void Shoot(float dt) {
        for(int j=0;j<Casters.Length;j++){
            if(volley[j]>0) {
                volley[j]+=dt;
                if(volley[j]>1.98f) volley[j]=0;
                continue;
            }
            for(int i=0;i<players;i++){
                float range=Casters[j]-team[i].x;
                if(range>0 && range<340 && !team[i].done) volley[j]=dt;
            }
        }
    }
    public bool Hazard(Runner p) {
        for(int j=0;j<Casters.Length;j++){
            if(volley[j]<AimTime) continue;
            Vector2 shot=Orb(j,volley[j]);
            if(Mathf.Abs(shot.x-p.x)<28 && shot.y>p.y-10 && shot.y<p.y+59 && p.dash<=0) return true;
        }
        for(int j=0;j<Rams.Length;j++)
            if(Mathf.Abs(p.x-Rams[j])<46 && p.y+(p.dash>0?23:50)>RamTip(j,clock)) return true;
        for(int j=0;j<Pits.Length;j++){
            if(p.x<Pits[j] || p.x>Landing(j,Heights[j].Length-1)+105) continue;
            if(p.y<15) return true;
            for(int k=0;k<Heights[j].Length;k++){
                float dx=Mathf.Abs(p.x-DeckX(j,k,clock));
                float below=DeckY(j,k,clock)-p.y;
                if(Bridge(j*5+k) && dx>67 && dx<104 && below>8 && below<68) return true;
            }
        }
        return false;
    }
    public static bool Fragile(int j,int k)=>k==0 || (k+j)%3==0;
    public static readonly int[] Bolts={19270,19470};
    public float Monster(int j)=>Foes[j]+hunt[j];
    void Attack(float dt) {
        for(int j=0;j<Foes.Length;j++){
            if((slain&(1<<j))!=0) continue;
            float x=Monster(j),dx=float.MaxValue;
            for(int i=0;i<players;i++) {
                var p=team[i];
                if(p.done || p.warp>0) continue;
                if(Mathf.Abs(p.x-x)<Mathf.Abs(dx)) dx=p.x-x;
            }
            if(Mathf.Abs(dx)>226) {alert[j]=0;continue;}
            facingRight[j]=dx>0;
            alert[j]+=dt;
            if(alert[j]<.36f) continue;
            float speed=alert[j]<.93f?154:92;
            float advance=Mathf.MoveTowards(0,dx,speed*dt);
            if(Floor(x+advance)) hunt[j]+=advance;
        }
    }
    public static float Drop(int j,float t)=>Mathf.Repeat(t+j*.7f,1.95f);
    public static float BoltHeight(float phase)=>Mathf.Max(0,540-850*(phase-.98f));
    public void StartRun(int a,int b) {
        stage=Running; age=clock=0; fire=-380; broken=slain=0;
        team[0]=new Runner{hero=a}; team[1]=new Runner{hero=b,x=-50};
        System.Array.Clear(volley,0,volley.Length);
        System.Array.Clear(fall,0,fall.Length);
        System.Array.Clear(hunt,0,hunt.Length);
        System.Array.Clear(alert,0,alert.Length);
        System.Array.Clear(facingRight,0,facingRight.Length);
    }
    public bool Bridge(int j)=>fall[j]==0 || clock-fall[j]<.86f;
    public bool Floor(float x) {
        for(int j=0;j<Gates.Length;j++)
            if(Keys[j]==0 && x>Gates[j] && x<Gates[j]+Rift) return false;
        for(int j=0;j<Pits.Length;j++)
            if(x>Pits[j] && x<Landing(j,Heights[j].Length-1)+105) return false;
        return true;
    }
    void Land(Runner p,float old) {
        p.ground=false;p.ride=-1;
        if(p.vy>0) return;
        float ground=Floor(p.x)?0:-1000;
        for(int j=0;j<Pits.Length;j++){
            if(p.x<Pits[j] || p.x>Pits[j]+800) continue;
            for(int k=0;k<Heights[j].Length;k++){
                int id=j*5+k;
                float h=DeckY(j,k,clock);
                if(!Bridge(id) || Mathf.Abs(p.x-DeckX(j,k,clock))>75 || old<h-1 || p.y>h) continue;
                ground=h;p.ride=id;
                if(Fragile(j,k) && fall[id]==0) fall[id]=clock;
            }
        }
        if(ground<0 || old<ground || p.y>ground) return;
        p.ground=true;p.y=ground;p.vy=0;
    }
    // Both runners must reach the book, including the landing after the final jump.
    public float Progress(int count) {
        var a=team[0];
        float distance=count==1?a.x:Mathf.Min(a.x,team[1].x);
        if(a.done && (count==1 || team[1].done)) return 1;
        return Mathf.Clamp(distance/Altar,0,.9999f);
    }
    public void Advance(float dt) {
        age+=dt; clock+=dt; Attack(dt); Shoot(dt);
        fire+=dt*Mathf.Lerp(126,178,Mathf.Clamp01((fire+380)/Altar));
    }
    public bool Step(int i,InputFrame f,float dt) {
        Runner p=team[i];
        if(p.done) return true;
        if(p.x<=fire+16) return false;
        if(p.ride>=0 && Bridge(p.ride)){
            int bank=p.ride/5,slot=p.ride%5;
            p.x+=DeckX(bank,slot,clock)-DeckX(bank,slot,clock-dt);
            p.y=DeckY(bank,slot,clock);
        }
        bool up=f.move.y>.55f;
        p.buffer=(up&&!p.up || (f.pressed&16)!=0)?.13f:p.buffer-dt;
        p.up=up;
        p.change-=dt; p.slash-=dt;
        if(p.warp>0){p.warp-=dt; return p.x>fire+16;}
        if(p.dash<=0 && p.slash<=0 && (f.pressed&32)!=0) {
            p.hero=(p.hero+1)%3; p.change=.22f;
        }
        if(p.hero==1 && (f.pressed&1)!=0) p.slash=.32f;
        if(p.hero==2 && p.ground && (f.pressed&2)!=0 && p.dash<=0) p.dash=.34f;
        if(p.ground) p.grace=.085f; else p.grace-=dt;
        if(p.grace>0 && p.buffer>0 && p.dash<=0){
            p.vy=540;p.grace=p.buffer=0;p.ground=false;
        }
        float x=p.x+dt*(p.dash>0?580:260*f.move.x);
        foreach(int entry in Thresholds) {
            if(p.x<entry && x>=entry) {
                p.origin=p.x;p.x=entry+190;p.warp=.32f;p.vy=p.y=0;p.ground=true;
                return true;
            }
        }
        for(int j=0;j<Gates.Length;j++) {
            float d=Gates[j]-p.x;
            if(Keys[j]==0 && p.hero==0 && d>=-12 && d<175 && (f.pressed&66)!=0){
                p.origin=p.x;p.x=Gates[j]+Rift+24;p.y=p.vy=0;p.ground=true;p.warp=.29f;
                return true;
            }
            if(Keys[j]==1 && p.slash>0 && d>=0 && d<103) broken|=1<<j;
            if(Keys[j]==1 && (broken&(1<<j))==0 && d>0) x=Mathf.Min(x,Gates[j]-26);
            if(Keys[j]==2 && x>Gates[j]-18 && x<Gates[j]+Tunnel+18) {
                if(Flame(j) && (p.dash<=0 || p.y>1)) return false;
                if(p.dash<=0 || p.y>1) x=p.x<Gates[j]?Gates[j]-18:Gates[j]+Tunnel+18;
                else p.dash=Mathf.Max(p.dash,.05f);
            }
        }
        p.x=x; p.dash-=dt;
        float old=p.y;
        p.vy-=1350*dt;p.y+=p.vy*dt;
        Land(p,old);
        if(Hazard(p)) return false;
        foreach(int saw in Saws)
            if(Mathf.Abs(x-saw)<42 && p.y<52+11*Mathf.Sin(clock*5+saw)) return false;
        if(x<=fire+16 || p.y< -86) return false;
        foreach(int spike in Spikes) if(Mathf.Abs(x-spike)<33 && p.y<24) return false;
        for(int j=0;j<Foes.Length;j++) {
            if((slain&(1<<j))!=0) continue;
            float d=Monster(j)-x;
            if(p.slash>0 && Mathf.Abs(d)<92 && p.y<68) slain|=1<<j;
            else if(Mathf.Abs(d)<32 && p.y<43 && p.dash<=0) return false;
        }
        for(int j=0;j<Bolts.Length;j++) {
            float phase=Drop(j,clock);
            if(Mathf.Abs(x-Bolts[j])<38 && phase>=.98f && BoltHeight(phase)<p.y+53 && BoltHeight(phase)>p.y-30) return false;
        }
        p.done=x>=Altar && p.y<85;
        return true;
    }
}
