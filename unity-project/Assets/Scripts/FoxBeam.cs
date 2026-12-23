using UnityEngine;

public partial class KnotGame
{
    const float Release=.76f,BeamDuration=1.68f;
    readonly Sprite[] casting=new Sprite[4];
    readonly SpriteRenderer[] sparks=new SpriteRenderer[14];
    SpriteRenderer core;
    // Local coordinates in the four 310-unit cells, measured from the feet.
    static readonly Vector2[] palm={new(-81,90),new(10,123),new(74,135),new(106,147)};
    static readonly float[] heel={285,285,290,290};
    static int BeamPose(float time)=>time<.24f?0:time<.61f?1:time<Release?2:3;
    // Ray against the two forward edges of the orthographic viewport.
    public static float BeamReach(Vector2 hand,Vector2 dir,Vector2 half)
    {
        if(dir.sqrMagnitude<.0001f) return 0;
        float Edge(float p,float d,float extent) => Mathf.Abs(d)<.00001f?
            float.PositiveInfinity:(Mathf.Sign(d)*extent-p)/d;
        return Mathf.Max(0,Mathf.Min(Edge(hand.x,dir.x,half.x),Edge(hand.y,dir.y,half.y)));
    }
    float BeamLength(Vector2 hand,Vector2 dir,float age) =>
        BeamReach(hand-(Vector2)view.transform.position,dir,new Vector2(view.aspect,1)*view.orthographicSize)*BeamGrowth(age);

    static float BeamGrowth(float age)=>Mathf.Clamp01((age-Release)/.095f);
    static float BeamPower(float age)=>Mathf.Clamp01(Mathf.Min(age/.62f,(BeamDuration-age)/.17f));
    static float Kick(float age)=>age<Release?0:Mathf.Exp(-8*(age-Release))*16;
    static Vector2 Palm(float age,float sign)
    {
        var pt=palm[BeamPose(age)];
        return new Vector2((pt.x-Kick(age))*sign,pt.y)/310;
    }
    static Vector2 Spark(int j,float age)
    {
        float a=j*2.4f+age*6;
        float r=age<Release?1-Mathf.Repeat(age*1.9f+j*.37f,1):Mathf.Repeat((age-Release)*2+j*.17f,1);
        return new Vector2(Mathf.Cos(a),Mathf.Sin(a))*r;
    }
    static Vector2 HandWorld(Vector2 body,float age,float sign)
        =>body-Vector2.up*.51f+Palm(age,sign)*2.08f;

    void LoadBeam()
    {
        var t=Resources.Load<Texture2D>("FoxBeam");
        int cell=t.width/2;
        for(int i=0;i<4;i++)
            casting[i]=Sprite.Create(t,new Rect(i%2*cell,(1-i/2)*cell,cell,cell),
                new Vector2(182f/310,1-heel[i]/310),cell,0,SpriteMeshType.FullRect);
    }
    void MakeBeam()
    {
        core=Shape("Núcleo astral",default,1,1,"FFFFFF",10);
        core.sprite=whirl;
        for(int j=0;j<sparks.Length;j++) {
            sparks[j]=Shape("Mota de carga",default,1,1,j%2==0?"67F7FF":"FFDBFF",9);
            sparks[j].sprite=prism;
        }
    }
    void DrawBeam(CombatArt a,float age)
    {
        int i=a.owner;
        float sign=a.dir.x<0?-1:1;
        var skin=skins[i];
        skin.sprite=casting[BeamPose(age)];
        skin.flipX=sign<0;
        skin.transform.localRotation=Quaternion.identity;
        skin.transform.localScale=Vector3.one*2.08f;
        skin.transform.localPosition=new Vector3(-Kick(age)*sign*2.08f/310,-.51f,0);
        Vector2 hand=HandWorld(bodies[i].position,age,sign);
        float power=BeamPower(age),length=BeamLength(hand,a.dir,age);
        var rotation=Quaternion.Euler(0,0,Mathf.Atan2(a.dir.y,a.dir.x)*Mathf.Rad2Deg);
        aperture.enabled=laser.enabled=age>=Release;
        aperture.transform.position=hand;
        aperture.transform.localScale=new Vector3(.84f,1.12f,1)*power;
        aperture.transform.rotation=rotation;
        laser.sprite=lightRays[(int)(age*36)%4];
        laser.transform.position=hand+a.dir*(length*.5f);
        laser.transform.rotation=rotation;
        laser.transform.localScale=new Vector3(length/8,(2+.15f*Mathf.Sin(age*62))*power,1);
        flare.enabled=core.enabled=true;
        flare.transform.position=core.transform.position=hand;
        core.transform.localRotation=Quaternion.Euler(0,0,-age*420);
        core.transform.localScale=Vector3.one*(power*(.52f+.055f*Mathf.Sin(age*41)));
        flare.transform.localScale=Vector3.one*power*(laser.enabled?2.6f:1.65f);
        for(int j=0;j<sparks.Length;j++) {
            var part=sparks[j];
            part.enabled=true;
            var v=Spark(j,age);
            part.transform.position=hand+v*1.2f;
            part.transform.rotation=Quaternion.Euler(0,0,Mathf.Atan2(v.y,v.x)*Mathf.Rad2Deg);
            part.transform.localScale=new Vector3(.17f,.043f,1)*power;
        }
    }
    void PreviewBeam(float centre,float foot,float size,float sign,float age,bool flip)
    {
        int pose=BeamPose(age);
        float power=BeamPower(age);
        float x=centre+sign*(155-182-Kick(age))*size/310;
        Stamp(casting[pose],x,foot-(heel[pose]-155)*size/310,size,size,0,flip);
        var hand=Palm(age,sign)*size;
        float hx=centre+hand.x,hy=foot-hand.y;
        if(age>=Release) {
            float length=(sign>0?uiWidth-hx-8:hx-uiWidth*.403f)*BeamGrowth(age);
            Stamp(arch,hx,hy,size*.34f*power,size*.48f*power);
            Stamp(lightRays[(int)(age*36)%4],hx+sign*length/2,hy,length,size*.52f*power,0,flip);
        }
        Stamp(halo,hx,hy,size*.88f*power,size*.88f*power);
        Stamp(whirl,hx,hy,size*.24f*power,size*.24f*power,age*420);
        for(int j=0;j<sparks.Length;j++) {
            Vector2 p=Spark(j,age)*size*.39f;
            Jewel(hx+p.x,hy-p.y,5*power,j%2==0?"71F8FF":"FFEAFF");
        }
    }
}
