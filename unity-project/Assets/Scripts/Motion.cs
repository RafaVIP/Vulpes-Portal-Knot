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
    readonly Sprite[] bottleFrames=new Sprite[4];
    // Weight shifts from the back foot to the front foot as the arm extends.
    Sprite BottlePose(float age,bool hit,out float offset,out float tilt)
    {
        float follow=age-GameState.BottleContact;
        int frame=age<.12f?0:age<.25f?1:follow<0?2:hit?-1:follow<.08f?2:follow<.30f?3:0;
        offset=.19f*Mathf.SmoothStep(0,1,(age-.2f)/.12f)*(1-Mathf.SmoothStep(0,1,follow/.36f));
        tilt=frame==1?8*Mathf.Sin((age-.12f)*24):frame==2?Mathf.Lerp(12,-6,(age-.25f)/.12f):0;
        if(frame<0) return poses[1,follow<.13f?7:8];
        return bottleFrames[frame];
    }
    void LoadPoses()
    {
        LoadLinkPoses();
        var bottle=Resources.Load<Texture2D>("PandaBottle");
        int cellWidth=bottle.width/2;
        for(int j=0;j<4;j++) {
            // The two rows have different foot baselines. Exclude the centre seam.
            int trim=Mathf.RoundToInt(cellWidth*(j<2?.054f:.084f));
            var rect=new Rect(j%2*cellWidth+3,(1-j/2)*cellWidth+trim,cellWidth-6,cellWidth-trim-4);
            bottleFrames[j]=Sprite.Create(bottle,rect,Vector2.one*.5f,cellWidth,0,SpriteMeshType.FullRect);
        }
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
                poses[h,f]=Sprite.Create(atlas,frame,new Vector2(.5f,.5f),cell,0,SpriteMeshType.FullRect);
            }
        }
    }

    void ResetMotion(int i)
    {
        airborne[i]=false;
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
        float dt=(lost||saving||s.campaignComplete)?0:Time.deltaTime;
        if(Mathf.Abs(speed.x)>.15f) left[i]=speed.x<0;
        skin.flipX=left[i];
        bool inAir=Mathf.Abs(speed.y)>.1f || !Physics2D.Raycast(bodies[i].position,Vector2.down,.58f,1<<Ground);
        if(airborne[i] && !inAir) landing[i]=.115f;
        airborne[i]=inAir;
        landing[i]=Mathf.Max(0,landing[i]-dt);
        float run=Mathf.Abs(speed.x);
        int pose=-1;
        if(inAir) pose=speed.y>0?6:7;
        else if(landing[i]>0) pose=8;
        else if(run>.15f) {
            stride[i]=Mathf.Repeat(stride[i]+dt*Mathf.Clamp(run*2.55f,7,21),6);
            pose=(int)stride[i];
        } else stride[i]=0;
        bool burst=run>8 && s.flash[i]>0;
        // Cooldowns and velocity are also available on the remote client.
        float elapsed=HeroStats.DashCooldown-s.cooldown[i*4+1];
        bool sliding=hero==2 && elapsed>=0 && elapsed<HeroStats.DashSeconds+.1f &&
            (Mathf.Abs(run-HeroStats.DashSpeed)<.1f || elapsed>=HeroStats.DashSeconds-.001f && !inAir);
        if(hero==2 && s.Gliding(i)) pose=WingPose(s.wingLeft);
        if(MirrorActive(i)) pose=MirrorPose;
        skin.sprite=pose<0?cast[hero]:poses[hero,pose];
        float height=pose<0?1.73f:1.89f;
        float lift=pose<0?.013f*Mathf.Sin(s.time*3+i):0;
        if(!inAir && (pose==0 || pose==3)) lift=.055f;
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
        float shift=0;
        if(hero==1 && s.bottleEnd>s.time && s.bottleOwner==i && !s.WindingUp && s.arts[1].left<=0) {
            skin.sprite=BottlePose(s.BottleAge,s.bottleHit,out shift,out tilt);
            skin.flipX=s.bottleSide<0;
            height=2.05f;
            shift*=height*s.bottleSide;
            tilt*=s.bottleSide;
            lift=(skin.sprite.bounds.size.y-1)*height*.5f;
        }
        art.localScale=Vector3.one*height;
        art.localPosition=new Vector3(shift,height*.5f-.52f+lift,0);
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
