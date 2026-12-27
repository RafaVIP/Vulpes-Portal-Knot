using UnityEngine;

public partial class KnotGame
{
    // Coordinates are measured from the lower left of each illustration.
    public readonly struct HeroPose
    {
        readonly int hero;
        readonly bool pair, moving;
        readonly GaitState travel;
        readonly float step, roll, reach, angle, lag, compression;
        readonly Vector2 align;

        // Eye positions relative to the foot line in each stride cell. Align
        // the upper body to a continuous arc without shifting the planted foot.
        static readonly Vector2[,] eyes={
            {new(.156f,.56f),new(.19f,.57f),new(.17f,.598f),new(.153f,.55f),new(.19f,.58f),new(.18f,.6f)},
            {new(.28f,.68f),new(.26f,.74f),new(.26f,.73f),new(.23f,.76f),new(.26f,.74f),new(.26f,.73f)},
            {new(.264f,.64f),new(.26f,.66f),new(.26f,.64f),new(.27f,.64f),new(.27f,.65f),new(.27f,.64f)}
        };
        readonly float breath, sway, wave, tip, flick;

        public HeroPose(int hero,float time,bool pair=false,bool moving=false,GaitState travel=default,int frame=-1,float stride=0,float recovery=0)
        {
            this.hero=hero;
            this.pair=pair;
            this.moving=moving;
            this.travel=travel;
            float cycleAngle=(stride-.5f)*Mathf.PI/3;
            bool walking=frame>=0 && frame<6;
            step=walking?Mathf.Sin(cycleAngle):0;
            roll=walking?Mathf.Cos(cycleAngle*2):0;
            reach=walking?(stride-frame-.5f)*Mathf.Lerp(.045f,.094f,travel.pace):0;
            compression=Mathf.Sin(Mathf.PI*Mathf.Clamp01(recovery/GaitState.Recovery))*
                (.012f+.032f*travel.force);
            align=walking?(hero==0?new Vector2(.17f,.574f):hero==1?new Vector2(.26f,.73f):
                new Vector2(.265f,.65f))-eyes[hero,frame]:Vector2.zero;
            if(frame==6 || frame==7) {
                // Ease from the tucked ascent to the open falling pose at the apex.
                float blend=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.56f,-.32f,travel.flight));
                Vector2 delta=hero==0?new Vector2(.058f,-.073f):
                    hero==1?new Vector2(-.056f,-.044f):new Vector2(-.05f,-.04f);
                align=delta*(frame==6?blend:blend-1);
            }
            angle=travel.tail+.063f*step+.034f*roll-compression*2;
            lag=travel.tip*.7f+(walking?.076f*Mathf.Sin(cycleAngle-.94f):0);
            float phase=time*(hero==1?1.65f:hero==2?2.25f:1.9f);
            float cycle=phase+.09f*Mathf.Sin(phase*.47f);
            breath=.5f-.5f*Mathf.Cos(cycle);
            sway=Mathf.Sin(cycle*.53f);
            float swing=cycle*.89f;
            wave=Mathf.Sin(swing);
            tip=Mathf.Sin(swing-.76f);
            flick=Mathf.Pow(Mathf.Max(0,Mathf.Cos(phase*.75f)),18)*Mathf.Sin(phase*5);
        }

        public bool SplitTail => hero==0 && !moving;

        // Trace the transparent channel between the flame and the cheek in Fox.png.
        public static float Seam(float y) =>
            .445f-.022f*W(.66f,.70f,y)+.018f*W(.70f,.74f,y)-.005f*W(.74f,.79f,y);

        static float W(float a,float b,float x) => Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,x));

        // Second order rotation for the small angles of secondary joints.
        static Vector2 Bend(Vector2 p,float x,float y,float angle)
        {
            Vector2 d=p-new Vector2(x,y);
            return angle*(new Vector2(-d.y,d.x)-.5f*angle*d);
        }

        public Vector2 Point(Vector2 p)
        {
            float x=p.x,y=p.y;
            if(moving) {
                float upper=W(.09f,.64f,y);
                float low=W(.38f,.1f,y);
                float amplitude=hero==1?.012f:hero==2?.021f:.016f;
                float bounce=roll*amplitude*(.4f+.6f*travel.pace);
                float lean=.03f*travel.pace+.045f*travel.turn-.021f*travel.flight;
                Vector2 body=p+upper*(align+new Vector2(lean,bounce-compression));
                body.x-=low*(reach+(x-.55f)*(.18f*(1-travel.pace)*Mathf.Abs(roll)));
                body.y+=upper*.024f*travel.flight;
                float arm=W(.68f,.49f,y)*W(.2f,.4f,y);
                body+=Bend(p,.66f,.56f,(.08f*step+.12f*travel.flight)*arm*W(.64f,.88f,x));
                float trailing=W(.49f,.22f,x)*W(.1f,.35f,y);
                if(hero==0) {
                    body+=Bend(p,.48f,.34f,angle*trailing);
                    body+=Bend(p,.26f,.49f,lag*trailing*W(.32f,.61f,y));
                } else {
                    float cloth=(hero==1?.06f:.10f)*step+.12f*travel.flight;
                    body+=Bend(p,.51f,.6f,cloth*trailing);
                }
                return body;
            }
            if(y<=.08f) return p;
            float torso=W(.08f,.62f,y);
            Vector2 q=p+torso*new Vector2((hero==1?.009f:.004f)*sway,-(hero==2?.012f:.009f)*breath);
            float head=W(.56f,.84f,y)*W(.45f,.54f,x);
            q+=Bend(p,.6f,.58f,.011f*wave*head);
            if(hero==0) {
                // Separate the silhouettes above the shoulder. Below it the tail
                // blends back into the hips so the belt stays in place.
                float split=W(.53f,.64f,y);
                float side=x<Seam(y)?1:0;
                float tail=Mathf.Lerp(W(.38f,.28f,x),side,split)*W(.09f,.27f,y);
                q.x+=split*Mathf.Lerp(.009f,-.029f,side);
                q.y-=tail*Mathf.Clamp(travel.tip,-.16f,.16f)*.12f;
                q+=Bend(p,.38f,.26f,.018f*wave*tail);
                q+=Bend(p,.18f,.47f,.025f*tip*tail*W(.43f,.75f,y));
                q+=Bend(p,.58f,.82f,.046f*flick*W(.82f,.98f,y)*W(.44f,.48f,x));
                float wrist=W(.23f,.43f,y)*W(.67f,.54f,y);
                q+=Bend(p,.71f,.45f,.054f*tip*wrist*W(.72f,.86f,x));
                q.y+=.005f*wave*wrist*W(.38f,.46f,x)*W(.58f,.49f,x);
            } else if(!pair) {
                float cloth=W(.42f,.15f,x)*W(.29f,.54f,y);
                q+=Bend(p,.46f,.6f,.036f*tip*cloth);
                float arm=W(.1f,.27f,y)*W(.56f,.4f,y);
                float swing=arm*(hero==2?.06f:.027f)*wave;
                q+=Bend(p,.77f,.46f,swing*W(.75f,.92f,x));
                q+=Bend(p,.43f,.46f,-swing*W(.46f,.31f,x));
            }
            return q;
        }
    }

    sealed partial class PoseMesh
    {
        const int N=32, Row=N+1;
        readonly Vector3[] points=new Vector3[Row*Row];
        readonly Vector2[] edge=new Vector2[Row*Row];
        readonly Vector2[] uv=new Vector2[Row*Row];
        public readonly Mesh mesh=new Mesh { name="Hero joints" };
        public readonly Material material=new Material(Resources.Load<Shader>("HeroPose"));
        public RenderTexture buffer;
        public MeshRenderer actor;

        public PoseMesh(bool menu)
        {
            var indices=new int[N*N*6];
            int k=0;
            for(int y=0;y<N;y++) for(int x=0;x<N;x++) {
                int a=y*Row+x;
                indices[k++]=a; indices[k++]=a+Row; indices[k++]=a+1;
                indices[k++]=a+1; indices[k++]=a+Row; indices[k++]=a+Row+1;
            }
            mesh.MarkDynamic();
            mesh.vertices=points;
            mesh.triangles=indices;
            if(menu) {
                buffer=new RenderTexture(640,640,0);
                material.SetInt("_Src",1);
                material.SetInt("_Dst",0);
            }
        }

        public void UpdatePose(HeroPose pose,Texture image,Color tint,Sprite frame=null,bool flip=false,SkillMotion skill=default,bool overlay=false)
        {
            material.mainTexture=image;
            material.SetColor("_Tint",tint);
            Rect rect=frame?frame.rect:new Rect(0,0,image.width,image.height);
            Vector2 scale=new Vector2(1f/image.width,1f/image.height);
            if(!buffer && frame) material.SetVector("_HeroFrame",new Vector4(
                rect.xMin*scale.x,rect.yMin*scale.y,rect.xMax*scale.x,rect.yMax*scale.y));
            for(int j=0;j<points.Length;j++) {
                Vector2 p=new Vector2((j%Row)/(float)N,(j/Row)/(float)N);
                // Keep a dedicated strip of transparent triangles between the two
                // contours. Its UVs track the notch even at low mip levels.
                edge[j]=Vector2.right;
                if(!skill.active && pose.SplitTail && p.y>=.5625f) {
                    int col=j%Row;
                    float seam=HeroPose.Seam(p.y);
                    if(col<=13) p.x=(seam-.004f)*col/13;
                    else p.x=Mathf.Lerp(seam+.004f,1,(col-14f)/(N-14));
                    edge[j]=new Vector2(p.x-seam,Mathf.InverseLerp(.5625f,.625f,p.y));
                }
                uv[j]=Vector2.Scale(rect.min+Vector2.Scale(p,rect.size),scale);
                var q=skill.Point(skill.active && !overlay?p:pose.Point(p));
                points[j]=buffer?(skill.active?(q-Vector2.one*.5f)/1.24f+Vector2.one*.5f:q):LocalSocket(frame,q,flip);
            }
            mesh.vertices=points;
            mesh.uv=uv;
            mesh.uv2=edge;
            mesh.RecalculateBounds();
        }
    }

    static Vector2 LocalSocket(Sprite frame,Vector2 point,bool flip)
    {
        var local=(Vector2.Scale(point,frame.rect.size)-frame.pivot)/frame.pixelsPerUnit;
        if(flip) local.x=-local.x;
        return local;
    }

    readonly PoseMesh[] rigs=new PoseMesh[4];
    const int EmberCount=21;
    readonly SpriteRenderer[,] foxEmbers=new SpriteRenderer[2,EmberCount];
    Sprite emberStar;

    Sprite EmberStar()
    {
        if(!emberStar) emberStar=Effect(64,64,(x,y)=>{
            float a=Mathf.Abs(x-31.5f)/32,b=Mathf.Abs(y-31.5f)/32;
            float r=a*a+b*b;
            float core=Mathf.Exp(-90*r)+Mathf.Exp(-130*a*b-4*r);
            var c=Color.Lerp(new Color(.58f,.12f,1),new Color(1,.92f,1),core);
            c.a=Mathf.Clamp01(core+.68f*Mathf.Exp(-5*r));
            return c;
        });
        return emberStar;
    }

    void PreparePose(int i)
    {
        var rig=rigs[i]??(rigs[i]=new PoseMesh(false));
        var obj=new GameObject("Articulaciones");
        obj.transform.SetParent(skins[i].transform,false);
        obj.AddComponent<MeshFilter>().sharedMesh=rig.mesh;
        rig.actor=obj.AddComponent<MeshRenderer>();
        rig.actor.sharedMaterial=rig.material;
        rig.actor.enabled=false;
        for(int j=0;j<EmberCount;j++) {
            var spark=foxEmbers[i,j]=Shape("Ascua",default,1,1,"FFFFFF",6);
            spark.sprite=EmberStar();
            spark.enabled=false;
        }
    }

    static Vector2 Ember(HeroPose pose,int frame,int j,float time,out float size)
    {
        float age=Mathf.Repeat(time*(1.1f+.13f*(j%5))+j*.618034f,1);
        bool tail=j<11;
        Vector2 root=tail?new Vector2(.213f,.69f):j<17?new Vector2(.87f,.55f):new Vector2(.46f,.45f);
        if(frame>=0) root=tail?new Vector2(.18f,frame<6?.63f:frame==8?.44f:.53f)
            :new Vector2(j<17?.8f:.53f,.45f);
        float phase=j*2.4f+age*4;
        size=(tail?.099f:.074f)*Mathf.Sin(age*Mathf.PI)*(1+.24f*Mathf.Cos(phase*3));
        return pose.Point(root)+new Vector2(Mathf.Cos(phase)*(tail?.081f:.041f)-age*(frame>=0?.13f:.025f),
            age*(tail?.215f:.124f)+Mathf.Sin(phase)*.023f);
    }

    void DrawPose(int i)
    {
        var skin=skins[i];
        var rig=rigs[i];
        int hero=Hero(i),frame=-1;
        for(int k=0;k<9;k++) if(skin.sprite==poses[hero,k]) {frame=k;break;}
        bool normal=skin.sprite==cast[hero] || frame>=0;
        var skill=CurrentSkill(i,hero,skin.sprite,frame);
        bool active=skin.enabled && skin.sprite && (normal || skill.active);
        rig.actor.enabled=skin.forceRenderingOff=active;
        var pose=new HeroPose(hero,s.time+i,false,frame>=0,travel[i],frame,stride[i],landing[i]);
        if(active) {
            rig.actor.sortingOrder=skin.sortingOrder;
            rig.UpdatePose(pose,skin.sprite.texture,skin.color,skin.sprite,skin.flipX,skill,normal);
        }
        for(int j=0;j<EmberCount;j++) {
            var spark=foxEmbers[i,j];
            spark.enabled=active && normal && hero==0 && s.transition==0;
            if(!spark.enabled) continue;
            var p=Ember(pose,frame,j,s.time,out float size);
            spark.transform.position=skin.transform.TransformPoint(LocalSocket(skin.sprite,p,skin.flipX));
            spark.transform.localScale=Vector3.one*(size*skin.transform.lossyScale.y);
        }
    }

    void IdlePortrait(int hero,Texture image,Rect area,bool flip,int slot,bool pair)
    {
        if(Event.current.type!=EventType.Repaint) return;
        float time=Time.unscaledTime+slot;
        var pose=new HeroPose(hero,time,pair);
        var rig=rigs[slot+2]??(rigs[slot+2]=new PoseMesh(true));
        rig.UpdatePose(pose,image,Color.white);
        PaintPose(rig,area,flip);
        if(hero!=0) return;
        for(int j=0;j<EmberCount;j++) {
            var p=Ember(pose,-1,j,time,out float size);
            float d=size*area.height;
            GUI.DrawTexture(new Rect(area.x+(flip?1-p.x:p.x)*area.width-d/2,
                area.y+(1-p.y)*area.height-d/2,d,d),EmberStar().texture);
        }
    }

    void StampSkill(Sprite frame,float x,float y,float w,float h,bool flip,SkillMotion skill)
    {
        if(Event.current.type!=EventType.Repaint) return;
        var rig=rigs[2]??(rigs[2]=new PoseMesh(true));
        rig.UpdatePose(default,frame.texture,Color.white,frame,false,skill);
        PaintPose(rig,new Rect(x-.62f*w,y-.62f*h,w*1.24f,h*1.24f),flip);
    }

    static void PaintPose(PoseMesh rig,Rect area,bool flip)
    {
        var previous=RenderTexture.active;
        GL.PushMatrix();
        try {
            RenderTexture.active=rig.buffer;
            GL.Clear(false,true,Color.clear);
            GL.LoadOrtho();
            rig.material.SetPass(0);
            Graphics.DrawMeshNow(rig.mesh,Matrix4x4.identity);
        } finally {
            GL.PopMatrix();
            RenderTexture.active=previous;
        }
        GUI.DrawTextureWithTexCoords(area,rig.buffer,flip?new Rect(1,0,-1,1):new Rect(0,0,1,1));
    }

    void OnDestroy()
    {
        foreach(var rig in foeRigs) {
            Destroy(rig.mesh);
            Destroy(rig.material);
        }
        foreach(var rig in rigs) if(rig!=null) {
            Destroy(rig.mesh);
            Destroy(rig.material);
            if(rig.buffer) Destroy(rig.buffer);
        }
        if(emberStar) { Destroy(emberStar.texture); Destroy(emberStar); }
    }
}
