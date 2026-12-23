using UnityEngine;

public partial class KnotGame
{
    readonly Sprite[,] poses=new Sprite[3,9];
    readonly float[] stride=new float[2], landing=new float[2], lastTrail=new float[2];
    readonly bool[] airborne=new bool[2];
    readonly SpriteRenderer[,] trail=new SpriteRenderer[2,4];
    readonly float[,] born=new float[2,4];
    readonly int[] cursor=new int[2];

    readonly Sprite[] slideFrames=new Sprite[4];
    static int SlideFrame(float progress) => progress<.21f?0:progress<.57f?1:progress<1?2:3;

    readonly Sprite[] rageFrames=new Sprite[4];
    static Color RageTint(float time) => new Color(1,.23f+.09f*Mathf.Sin(time*15),.26f);
    static int RageFrame(float age) => age<.12f?0:age<.24f?1:age<.35f?0:age<.46f?1:age<GameState.NoseRub?2:3;
    void LoadPoses()
    {
        // Origins in the 418 px stride cells, measured at the supporting foot.
        Vector2[] foxFeet={new(257,374),new(243,384),new(258,386),new(264,366),new(244,386),
            new(256,386),new(247,366),new(244,370),new(252,386)};
        var rage=Resources.Load<Texture2D>("PandaRage");
        int cellSize=rage.width/2;
        for(int j=0;j<4;j++)
            rageFrames[j]=Sprite.Create(rage,new Rect(j%2*cellSize,(1-j/2)*cellSize,cellSize,cellSize),
                Vector2.one*.5f,cellSize,0,SpriteMeshType.FullRect);
        var sheet=Resources.Load<Texture2D>("PenguinSlide");
        int side=sheet.width/2;
        for(int j=0;j<4;j++) {
            // Trim below the belly so every pose rests on the same ground line.
            int trim=Mathf.RoundToInt(side*(j<2?.204f:.212f));
            var rect=new Rect(j%2*side,(1-j/2)*side+trim,side,side-trim);
            slideFrames[j]=Sprite.Create(sheet,rect,Vector2.one*.5f,side,0,SpriteMeshType.FullRect);
        }
        string[] files={"FoxMotion","PandaMotion","PenguinMotion"};
        for(int h=0;h<3;h++) {
            var atlas=Resources.Load<Texture2D>(files[h]);
            int cell=atlas.width/3;
            for(int f=0;f<9;f++) {
                var frame=new Rect(f%3*cell,(2-f/3)*cell,cell,cell);
                var pivot=h==0?new Vector2(foxFeet[f].x/418,1-foxFeet[f].y/418):Vector2.one*.5f;
                poses[h,f]=Sprite.Create(atlas,frame,pivot,cell,0,SpriteMeshType.FullRect);
            }
        }
    }

    // A separate filter per player keeps visual inertia out of the simulation.
    readonly GaitState[] travel=new GaitState[2];
    public struct GaitState
    {
        public const float Recovery=.16f;
        public float pace, flight, force, tail, tip, turn;
        float previousFall, previousSpeed;
        int owner;

        public static float Advance(float phase,float speed,float maxSpeed,int hero,float dt)
        {
            float rate=hero==1?13.5f:hero==2?17f:16f;
            float fraction=Mathf.Clamp01(Mathf.Abs(speed)/maxSpeed);
            return Mathf.Repeat(phase+dt*rate*Mathf.Sqrt(fraction),6);
        }

        public void Step(int hero,Vector2 velocity,float maxSpeed,bool air,bool touched,float dt)
        {
            if(owner!=hero+1) { this=default; owner=hero+1; }
            if(dt<=0) return;
            float vx=Mathf.Clamp(velocity.x/maxSpeed,-1,1);
            float speed=Mathf.Abs(vx);
            if(previousSpeed*vx<0) turn=1;
            if(air) previousFall=Mathf.Max(previousFall,-velocity.y);
            if(touched) force=Mathf.Clamp01(previousFall/10);
            if(!air) previousFall=0;
            pace=Mathf.Lerp(pace,speed,1-Mathf.Exp(-13*dt));
            flight=Mathf.Lerp(flight,air?Mathf.Clamp(velocity.y/10,-1,1):0,1-Mathf.Exp(-18*dt));
            turn*=Mathf.Exp(-8*dt);
            // Rising pulls the tail down, descent lets it float above the hips.
            float target=.19f*flight+.055f*pace+.12f*(speed-pace)+.15f*turn;
            tail=Mathf.Lerp(tail,target,1-Mathf.Exp(-14*dt));
            tip=Mathf.Lerp(tip,tail,1-Mathf.Exp(-9*dt));
            previousSpeed=vx;
        }
    }

    void ResetMotion(int i)
    {
        airborne[i]=false;
        travel[i]=default;
        stride[i]=landing[i]=0;
        lastTrail[i]=-1;
        for(int j=0;j<4;j++) {
            trail[i,j]=Shape("Eco",default,1,1,"FFFFFF",3);
            trail[i,j].enabled=false;
            born[i,j]=-1;
        }
    }

    static int WingPose(float t) => Mathf.Sin(26*t)>0?6:7;
    void AnimatePlayer(int i)
    {
        var hero=Hero(i);
        var speed=s.velocity[i];
        var skin=skins[i];
        var art=skin.transform;
        float dt=(paused||lost||saving||s.campaignComplete)?0:Time.deltaTime;
        if(Mathf.Abs(speed.x)>.15f) left[i]=speed.x<0;
        skin.flipX=left[i];
        bool inAir=Mathf.Abs(speed.y)>.1f || !Physics2D.Raycast(bodies[i].position,Vector2.down,.58f,1<<Ground);
        bool touched=airborne[i] && !inAir;
        float maxSpeed=Mathf.Max(.1f,tuning.speed*HeroStats.For(hero).speedFactor);
        travel[i].Step(hero,speed,maxSpeed,inAir,touched,dt);
        if(touched) landing[i]=GaitState.Recovery;
        if(inAir) landing[i]=0;
        airborne[i]=inAir;
        landing[i]=Mathf.Max(0,landing[i]-dt);
        float run=Mathf.Abs(speed.x);
        int pose=-1;
        if(inAir) pose=speed.y>0?6:7;
        else if(landing[i]>(run>.15f?.09f:0)) pose=8;
        else if(run>.15f) {
            stride[i]=GaitState.Advance(stride[i],run,maxSpeed,hero,dt);
            pose=(int)stride[i];
        } else stride[i]=0;
        bool burst=run>8 && s.flash[i]>0;
        // Cooldowns and velocity are also available on the remote client.
        float elapsed=HeroStats.DashCooldown-s.cooldown[i*4+1];
        bool sliding=hero==2 && elapsed>=0 && elapsed<HeroStats.DashSeconds+.1f &&
            (Mathf.Abs(run-HeroStats.DashSpeed)<.1f || elapsed>=HeroStats.DashSeconds-.001f && !inAir);
        if(hero==2 && s.Gliding(i)) pose=WingPose(s.wingLeft);
        bool guarding=MirrorActive(i);
        skin.sprite=pose<0?cast[hero]:poses[hero,pose];
        float height=pose<0?1.73f:1.89f;
        float lift=0;

        float tilt=0;
        if(burst && hero==1) tilt=360*Mathf.Clamp01((.4f-s.flash[i])/.38f)*(left[i]?1:-1);
        if(sliding) {
            int frame=SlideFrame(elapsed/HeroStats.DashSeconds);
            skin.sprite=slideFrames[frame];
            height=2.32f;
            lift=(skin.sprite.bounds.size.y-1)*height*.5f+(frame==0?.09f:0);
        }
        if(hero==1 && (s.WindingUp || s.Enraged(hero) && pose<0)) {
            skin.sprite=rageFrames[RageFrame(GameState.NoseRub-s.rubLeft)];
            height=1.83f; lift=-.04f;
        }
        if(hero==0) {
            if(guarding) skin.sprite=guardFrames[GuardFrame(1.4f-s.mirror)];
            if(guarding || pose>=0) {
                height=guarding?FoxScale:2.08f;
                lift=-height*.5f;
            }
        }
        art.localScale=Vector3.one*height;
        art.localPosition=new Vector3(0,height*.5f-.52f+lift,0);
        art.localRotation=Quaternion.Euler(0,0,tilt);
        if(s.flash[i]>0 && s.time-lastTrail[i]>.045f && (burst || inAir || s.echo>0)) {
            int j=cursor[i]++%4;
            var echoSkin=trail[i,j];
            echoSkin.sprite=skin.sprite;
            echoSkin.flipX=skin.flipX;
            echoSkin.transform.SetPositionAndRotation(art.position,art.rotation);
            echoSkin.transform.localScale=art.localScale;
            born[i,j]=lastTrail[i]=s.time;
        }
        for(int j=0;j<4;j++) {
            float fade=1-(s.time-born[i,j])/.18f;
            var echoSkin=trail[i,j];
            echoSkin.enabled=fade>0;
            if(fade>0) {
                var c=Ink(accents[hero]);
                c.a=.32f*fade;
                echoSkin.color=c;
            }
        }
    }
}
