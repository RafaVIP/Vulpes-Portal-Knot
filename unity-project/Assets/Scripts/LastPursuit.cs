using UnityEngine;

// Fixed-step side view. Coordinates are in design pixels above the nave floor.
[System.Serializable]
public class LastPursuit
{
    public const int Intro=1, Running=2, Burned=3, Taken=4;
    public const float Altar=14200, Rift=410, Tunnel=128;
    public int stage,broken,slain;
    public float age,clock,fire=-380;
    public float[] fall=new float[Pits.Length];
    [System.Serializable]
    public class Runner {
        public float x,y,vy,dash,slash,warp,buffer,grace,change,origin;
        public int hero;
        public bool up,ground=true,done;
    }
    public Runner[] team={new Runner(),new Runner()};
    public static readonly int[] Gates={980,2380,3690,4950,6580,7770,9080,10660,11970};
    public static readonly int[] Keys={0,2,1,0,1,2,0,2,1};
    public static readonly int[] Spikes={390,2940,4380,7070,8480,10170,11330,12610,13470};
    public static readonly int[] Foes={700,2110,3290,4680,5690,6810,7440,8160,8780,10990,11650,12900};
    public static readonly int[] Pits={1500,3900,6110,9650,12150};
    public static readonly int[] Bolts={13190,13750,14070};
    public static float Monster(int j,float t)=>Foes[j]+30*Mathf.Sin(3*t+j);
    public static float Drop(int j,float t)=>Mathf.Repeat(t+j*.7f,1.95f);
    public static float BoltHeight(float phase)=>Mathf.Max(0,540-850*(phase-.98f));
    public void StartRun(int a,int b) {
        stage=Running; age=clock=0; fire=-380; broken=slain=0;
        team[0]=new Runner{hero=a}; team[1]=new Runner{hero=b,x=-50};
        System.Array.Clear(fall,0,fall.Length);
    }
    public bool Bridge(int j)=>fall[j]==0 || clock-fall[j]<.68f;
    public bool Floor(float x) {
        for(int j=0;j<Gates.Length;j++)
            if(Keys[j]==0 && x>Gates[j] && x<Gates[j]+Rift) return false;
        for(int j=0;j<Pits.Length;j++){
            float u=x-Pits[j];
            if(u>0 && u<280 && !(u>=65 && u<=187 && Bridge(j))) return false;
        }
        return true;
    }
    public void Advance(float dt) {
        age+=dt; clock+=dt;
        fire+=dt*Mathf.Lerp(126,178,Mathf.Clamp01((fire+380)/Altar));
    }
    public bool Step(int i,InputFrame f,float dt) {
        Runner p=team[i];
        if(p.done) return true;
        if(p.x<=fire+16) return false;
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
        for(int j=0;j<Gates.Length;j++) {
            float d=Gates[j]-p.x;
            if(Keys[j]==0 && p.hero==0 && d>=-12 && d<175 && (f.pressed&66)!=0){
                p.origin=p.x;p.x=Gates[j]+Rift+24;p.y=p.vy=0;p.ground=true;p.warp=.29f;
                return true;
            }
            if(Keys[j]==1 && p.slash>0 && d>=0 && d<103) broken|=1<<j;
            if(Keys[j]==1 && (broken&(1<<j))==0 && d>0) x=Mathf.Min(x,Gates[j]-26);
            if(Keys[j]==2 && x>Gates[j]-18 && x<Gates[j]+Tunnel+18) {
                if(p.dash<=0 || p.y>1) x=p.x<Gates[j]?Gates[j]-18:Gates[j]+Tunnel+18;
                else p.dash=Mathf.Max(p.dash,.05f);
            }
        }
        p.x=x; p.dash-=dt;
        float old=p.y;
        p.vy-=1350*dt;p.y+=p.vy*dt;
        p.ground=old>=0 && p.y<=0 && Floor(x);
        if(p.ground) {
            p.vy=p.y=0;
            for(int j=0;j<Pits.Length;j++) if(fall[j]==0 && Mathf.Abs(x-Pits[j]-126)<=61) fall[j]=clock;
        }
        if(x<=fire+16 || p.y< -86) return false;
        foreach(int spike in Spikes) if(Mathf.Abs(x-spike)<33 && p.y<24) return false;
        for(int j=0;j<Foes.Length;j++) {
            if((slain&(1<<j))!=0) continue;
            float d=Monster(j,clock)-x;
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
