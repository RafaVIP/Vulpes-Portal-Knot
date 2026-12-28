using UnityEngine;

public partial class KnotGame
{
    // A short pause at each landing lets the party board from either side.
    public static float LiftOffset(float travel,float clock)
    {
        const float wait=1.25f;
        float ride=travel/3.6f;
        return travel*Mathf.Clamp01((Mathf.PingPong(clock,ride+wait)-wait*.5f)/ride);
    }
    readonly SpriteRenderer[] frostLocks=new SpriteRenderer[2];
    bool ExitLift(Surface f) => s.levelId switch {
        4=>f.origin==Vector2.zero, 5=>f.origin.x>70,
        6=>f.origin==Vector2.zero, 7=>f.travel==31, 8=>f.travel==6,
        9=>f.origin.x==0 && f.origin.y==26, 10=>f.travel==21, _=>false
    };
    public static float FrostReturnClock(float time)
    {
        // Add a full walking interval at the top without slowing either trip.
        const float half=27f/3.6f+1.25f;
        float phase=Mathf.Repeat(time,2*half+2);
        return phase-Mathf.Clamp(phase-half,0,2);
    }
    void BoardFrostLift()
    {
        if(s.descentStart>=0 || flight) return;
        var top=plan.Local(44,36.5f);
        for(int i=0;i<party;i++) {
            var d=bodies[i].position-top;
            if(Mathf.Abs(d.x)>1.65f || Mathf.Abs(d.y)>.24f) return;
        }
        s.descentStart=s.railTime;
    }
    void InstallLifts()
    {
        if(s.levelId==5) {
            for(int k=0;k<2;k++) {
                var centre=k==0?plan.Local(49,40):plan.Local(111,13);
                frostLocks[k]=Shape("Sello de escarcha",centre,.85f,8,"87EAFF",2);
                for(int j=-3;j<=3;j++){
                    var seal=Shape("Runa de hielo",centre+Vector2.up*j,.48f,.48f,"254B83",3);
                    seal.transform.rotation=Quaternion.Euler(0,0,45);
                    seal.transform.SetParent(frostLocks[k].transform,true);
                }
            }
        }
        foreach(var l in plan.lifts) {
            Vector2 p=plan.Local(l.x,l.y);
            Rock(p.x,p.y,3.9f,true);
            var f=surfaces[surfaces.Count-1];
            f.travel=l.end-l.y;
            string c=s.levelId==5?"99F9FF":s.levelId==7?"BAF285":"FFC75F";
            void Part(float x,float y,float w,float h,string color,float angle=0){
                var a=Shape("Cabina",p+new Vector2(x,y),w,h,color,1);
                a.transform.rotation=Quaternion.Euler(0,0,angle);
                a.transform.SetParent(f.root,true);
            }
            Part(0,-.325f,3.9f,.65f,"100D20");
            Part(0,-.3f,3.82f,.51f,c);
            Part(0,-.055f,3.9f,.11f,"FFFFED");
            for(int j=-3;j<=3;j++) Part(j*.51f,-.33f,.2f,.44f,"2C2031",-32);
            for(int j=-1;j<=1;j+=2){
                Part(j*1.64f,.57f,.105f,1.14f,c);
                Part(j*1.22f,.52f,.11f,1.26f,c,-j*41);
            }
        }
    }
    void MoveAtlas()
    {
        if(s.levelId==5) {
            frostLocks[0].gameObject.SetActive((s.nodes&1)==0);
            frostLocks[1].gameObject.SetActive(!Full);
        }
        if(Full && s.exitLiftStart<0) s.exitLiftStart=s.railTime;
        for(int j=0;j<surfaces.Count;j++){
            var f=surfaces[j];
            Vector2 p=f.origin;
            float time=s.railTime;
            if(f.kind=="e"){
                float pulse=Mathf.Sin(time*1.7f+j*1.04f);
                bool sealedBalcony=s.levelId==10 && f.origin.y+plan.oy>71 && !Full;
                f.solid.enabled=!sealedBalcony && (pulse>-.63f || s.reflect>0 || s.freeze>0);
                f.tile.color=!f.solid.enabled?new Color(.5f,.7f,1,.19f):
                    pulse<-.32f && s.reflect<=0?new Color(1,.55f,.67f,.77f):Color.white;
                continue;
            }
            if(f.kind=="lift") {
                // Start above the entrance, with the lower cabin below the landing.
                // Give both players time to choose a branch before the first pickup.
                if(f.origin==Vector2.zero) time+=f.travel/3.6f+1.25f;
                if(ExitLift(f)) time=Full?Mathf.Max(0,s.railTime-s.exitLiftStart):0;
                if(s.levelId==5 && ExitLift(f)) time=FrostReturnClock(time);
                if(s.levelId==5 && !ExitLift(f))
                    time=f.travel/3.6f+1.25f+(s.descentStart<0?0:s.railTime-s.descentStart);
                float raised=LiftOffset(f.travel,time);
                // Clear the one-way contact from below before handing riders to the landing.
                if(s.levelId==5 && ExitLift(f))
                    raised+=.14f*Mathf.SmoothStep(0,1,Mathf.InverseLerp(f.travel-.6f,f.travel,raised));
                p.y+=raised;
            }
            else if(f.kind=="m"){
                float a=time*1.12f+j*.94f;
                p+=s.levelId==4?new Vector2(1.24f*Mathf.Sin(a),.22f*(1-Mathf.Cos(a*2))):
                    new Vector2(1.12f*Mathf.Sin(a),.17f*Mathf.Sin(a));
            } else continue;
            if(f.ropes!=null) {
                for(int k=0;k<f.ropes.Length;k++) {
                    var t=f.ropes[k];
                    Vector2 d=p+Vector2.right*((k%2==0?-1:1)*f.width*.34f)-f.pulley;
                    t.position=f.pulley+d*.5f;
                    t.localScale=new Vector3(d.magnitude,k<2?.15f:.06f,1);
                    t.rotation=Quaternion.Euler(0,0,Mathf.Atan2(d.y,d.x)*Mathf.Rad2Deg);
                }
            }
            f.delta=p-(Vector2)f.root.position;
            // A reloaded checkpoint or newly powered lift may begin midway along its track.
            if(f.delta.sqrMagnitude>.25f) f.delta=Vector2.zero;
            f.root.position=p;
            anchors[j]=p+Vector2.up;
        }
    }

    readonly float[] dropTime=new float[2];
    readonly Collider2D[] dropping=new Collider2D[2];
    bool DropToBalcony(int i,InputFrame frame,RaycastHit2D ground,ref Vector2 v)
    {
        if(dropping[i]){
            if(s.time>=dropTime[i]){
                Physics2D.IgnoreCollision(bodies[i].GetComponent<Collider2D>(),dropping[i],false);
                dropping[i]=null;
            }else return true;
        }
        if(!ground || frame.move.y>-.5f || (frame.pressed&16)==0) return false;
        var f=surfaces.Find(a=>a.solid==ground.collider);
        if(f==null || (f.kind!="h" && f.kind!="b" && f.kind!="p" && f.kind!="lift")) return false;
        dropping[i]=ground.collider;dropTime[i]=s.time+.3f;
        Physics2D.IgnoreCollision(bodies[i].GetComponent<Collider2D>(),ground.collider);
        jump[i]=grace[i]=0;
        v.y=-2.3f;
        return true;
    }
}
