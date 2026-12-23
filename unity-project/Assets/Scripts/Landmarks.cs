using UnityEngine;
using System.Collections.Generic;

public partial class KnotGame
{
    sealed class Landmark
    {
        public int index;
        public Vector2 home;
        public SpriteRenderer prop,light,cord;
        public SpriteRenderer[] flecks=new SpriteRenderer[4];
        public float size,phase;
    }
    readonly List<Landmark> landmarks=new();
    readonly Sprite[] relicArt=new Sprite[10];
    static readonly string[] relicNames={"Farol de cerezo","Noria","Montacargas","Péndulo","Aguja de hielo",
        "Carta celeste","Hongos del pozo","Fragmento del riel","Estandarte solar","Incensario"};
    static readonly float[] propSize={1.42f,3.25f,1.86f,1.45f,2.4f,2.64f,1.94f,1.66f,2.55f,1.85f};
    static readonly string[] glints={"FFBBDA","8EE9FF","FFB260","59FFE1","BDEEFF","FFE9AC","8FFFE0","FF77ED","FFDE84","FF7644"};

    void LoadRelics()
    {
        if(relicArt[0]) return;
        var tex=Resources.Load<Texture2D>("Relics");
        // Bounds in the original illustration, measured from the top left.
        void Cut(int slot,int x,int y,int w,int h,float pivot=.5f)
        {
            relicArt[slot]=Sprite.Create(tex,new Rect(x,tex.height-y-h,w,h),
                new Vector2(.5f,pivot),h,0,SpriteMeshType.FullRect);
        }
        Cut(0,58,5,274,427,.92f);
        Cut(1,377,38,354,354);
        Cut(2,763,5,266,392,.92f);
        Cut(3,1142,5,192,416,.92f);
        Cut(4,1394,0,380,432);
        Cut(5,5,440,375,394);
        Cut(6,390,440,316,408,.075f);
        Cut(7,727,455,330,394);
        Cut(8,1113,433,249,440,.9f);
        Cut(9,1450,433,265,426,.94f);
    }

    void PlaceLandmarks()
    {
        landmarks.Clear();
        if(s.bonus>0 || s.arena) return;
        LoadRelics();
        int n=s.levelId;
        var route=Layout(n);
        for(int i=1;i<surfaces.Count-1;i++) {
            if(route[i-1].node>=0) continue;
            var f=surfaces[i];
            var p=f.origin;
            // Follow the actual paths, including the stacked galleries and return routes.
            float spacing=n==2 || n==6?7:5.6f;
            if(landmarks.Exists(a=>Mathf.Abs(a.home.x-p.x)<spacing && Mathf.Abs(a.home.y-p.y)<4.8f)) continue;
            if((p-new Vector2(exit,finishHeight)).sqrMagnitude<10) continue;
            int k=landmarks.Count;
            float size=propSize[n-1]*(.85f+.09f*(k%4));
            var prop=Shape(relicNames[n-1],p,size,size,"FFFFFF",-12);
            prop.sprite=relicArt[n-1];
            prop.color=new Color(.8f,.82f,.94f,.84f);
            var l=new Landmark{index=i,home=p,phase=2.4f*i,size=size,prop=prop};
            l.light=Shape("Luz reflejada",p,size,size,glints[n-1],-11);
            l.light.sprite=halo;
            if(n==1 || n==3 || n==4 || n==9 || n==10)
                l.cord=Shape("Suspensión",p,1,1,"695168",-13);
            for(int j=0;j<l.flecks.Length;j++) {
                var bit=l.flecks[j]=Shape("Detalle ambiental",p,1,1,glints[n-1],-10);
                bit.sprite=n==5?flake:n==8?prism:n==9?petal:halo;
            }
            landmarks.Add(l);
        }
        AnimateLandmarks(0);
    }

    void AnimateLandmarks(float time)
    {
        int n=s.levelId;
        foreach(var l in landmarks) {
            var f=surfaces[l.index];
            float t=time+l.phase, wave=Mathf.Sin(t*1.65f);
            float rail=s.railTime*1.55f+l.phase;
            float size=l.size, angle=0, pulse=.35f+.16f*wave;
            Vector2 p=l.home,light=Vector2.zero;
            Vector2 top=p+Vector2.up*9;
            switch(n) {
                case 1:
                    p+=new Vector2(.22f*wave,3.95f+.22f*Mathf.Cos(l.phase));
                    angle=10*wave; light.y=-.32f; break;
                case 2:
                    p.y+=.08f;
                    angle=(f.origin.y>2?1:-1)*s.railTime*36;
                    light.y=-.35f; break;
                case 3:
                    p.y+=4.3f+1.4f*Mathf.Sin(.88f*t);
                    angle=3*wave; light.y=-.46f; break;
                case 4:
                    top.y=p.y+5.7f;
                    angle=26*Mathf.Sin(rail);
                    p=top+(Vector2)(Quaternion.Euler(0,0,angle)*Vector3.down)*2.65f;
                    light.y=-.38f; break;
                case 5:
                    p.y+=2.76f+.18f*wave;
                    angle=4*Mathf.Sin(t); break;
                case 6:
                    p.y+=2.35f;
                    angle=14*t;
                    pulse=f.solid.enabled?.52f:.09f; break;
                case 7:
                    p.x+=f.width*.29f;
                    p.y-=.05f;
                    light.y=.62f; break;
                case 8:
                    p=Vector2.Lerp(p,f.root.position,.72f)+Vector2.up*(2.6f+.24f*wave);
                    angle=18*Mathf.Sin(.74f*t); break;
                case 9:
                    p.y+=4.6f;
                    angle=7+6*wave;
                    light.y=-.37f; break;
                case 10:
                    p.y+=4.1f;
                    p.x+=.42f*wave;
                    angle=7*wave;
                    light.y=-.5f;
                    pulse=.6f+.17f*Mathf.Sin(t*13)+.09f*Mathf.Sin(t*24); break;
            }
            var rot=Quaternion.Euler(0,0,angle);
            l.prop.transform.SetPositionAndRotation(p,rot);
            if(n==9 || n==7) l.prop.transform.localScale=new Vector3(size*(1+.045f*wave),size*(1+.032f*Mathf.Cos(2*t)),1);
            if(l.cord) ThreadSegment(l.cord,top,p,n==3?.063f:.032f,new Color(.33f,.24f,.32f,.8f));
            Vector2 centre=p+(Vector2)(rot*(Vector3)(light*size));
            l.light.transform.position=centre;
            var tint=l.light.color;
            tint.a=pulse;
            l.light.color=tint;
            for(int j=0;j<l.flecks.Length;j++) {
                float u=Mathf.Repeat(t*(n==2?.93f:.39f)+j*.25f,1);
                float a=t*.85f+j*1.571f;
                float r=.13f*Mathf.Sin(u*Mathf.PI);
                Vector2 offset=new Vector2(.56f*Mathf.Sin(a+u*3),u*1.38f);
                if(n==2 || n==5) offset=new Vector2((j-1.5f)*.23f,-u*u*1.7f-.28f);
                if(n==6 || n==8 || n==1) offset=new Vector2(Mathf.Cos(a),Mathf.Sin(a))*(size*.6f);
                if(n==9) offset.y*=2;
                var tr=l.flecks[j].transform;
                tr.SetPositionAndRotation(centre+offset,Quaternion.Euler(0,0,n==2?0:a*55));
                tr.localScale=new Vector3(r,n==2?r*3:r,1);
            }
        }
    }
}
