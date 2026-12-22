using UnityEngine;

public partial class KnotGame
{
    readonly Sprite[,] poses=new Sprite[3,9];
    readonly float[] stride=new float[2], landing=new float[2], lastTrail=new float[2];
    readonly bool[] airborne=new bool[2];
    readonly SpriteRenderer[,] trail=new SpriteRenderer[2,4];
    readonly float[,] born=new float[2,4];
    readonly int[] cursor=new int[2];

    void LoadPoses()
    {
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
        if(burst && hero==2) pose=8;
        if(hero==1 && s.slam && speed.y<0) pose=8;
        if(MirrorActive(i)) pose=MirrorPose;
        skin.sprite=pose<0?cast[hero]:poses[hero,pose];
        float height=pose<0?1.73f:1.89f;
        float lift=pose<0?.013f*Mathf.Sin(s.time*3+i):0;
        if(!inAir && (pose==0 || pose==3)) lift=.055f;
        float tilt=0;
        if(burst && hero==1) tilt=360*Mathf.Clamp01((.4f-s.flash[i])/.38f)*(left[i]?1:-1);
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
