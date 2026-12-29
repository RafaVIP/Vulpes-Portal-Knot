using UnityEngine;

public partial class KnotGame
{
    Sprite shrine,tree,island,cathedralSky,petal,dial,flake,shaft;
    readonly SpriteRenderer[] sunbeams=new SpriteRenderer[4];
    readonly Sprite[] horizons=new Sprite[10];
    readonly SpriteRenderer[] motes=new SpriteRenderer[72];
    readonly Transform[] scenery=new Transform[3];
    readonly bool[] left={false,true};
    SpriteRenderer gateLight;
    Transform clockwork;
    static Sprite Illustration(string key)
    {
        var t=Resources.Load<Texture2D>(key);
        return Sprite.Create(t,new Rect(0,0,t.width,t.height),Vector2.one*.5f,t.height,0,SpriteMeshType.FullRect);
    }
    Transform Decorate(string id,Vector2 foot,float size,Sprite sprite,int order)
    {
        var sr=Shape(id,foot+Vector2.up*size*.5f,size,size,"FFFFFF",order);
        sr.sprite=sprite;
        return sr.transform;
    }
    void Landscape()
    {
        int n=s.levelId;
        sky.sprite=Cathedral?cathedralSky:Horizon(n-1);
        if(!dial) dial=Sprite.Create(orbit,new Rect(0,0,512,512),Vector2.one*.5f,512);
        if(!petal) {
            petal=Effect(96,96,(x,y)=>{
                float u=(x-48)/47f,v=(y-48)/47f+.2f*u*u;
                float d=u*u+v*v*3.4f;
                return new Color(1,1-.26f*Mathf.Abs(v),1,Mathf.Clamp01((1-d)*20));
            });
            flake=Effect(96,96,(x,y)=>{
                Vector2 p=new Vector2(x-48,y-48);
                float a=Mathf.Atan2(p.y,p.x),r=p.magnitude;
                return new Color(1,1,1,Mathf.Clamp01((45-r)*.4f)*Mathf.Clamp01(4-Mathf.Abs(Mathf.Sin(3*a))*r*.4f));
            });
            shaft=Effect(256,512,(x,y)=>{
                float t=y/512f,u=Mathf.Abs(x-128)/(55+73*t);
                float rays=.74f+.16f*Mathf.Cos(u*13)+.1f*Mathf.Cos(u*34);
                return new Color(1,1,1,rays*Mathf.SmoothStep(1,0,u)*(1-t));
            });
        }
        for(int i=0;i<sunbeams.Length;i++) {
            var beam=sunbeams[i]=Shape("Luz ambiental",default,1,1,palettes[n-1],-22);
            beam.sprite=shaft;
            beam.transform.rotation=Quaternion.Euler(0,0,n==3 || n==10?166+i*3:-23+i*3);
        }
        for(int i=0;i<motes.Length;i++) {
            var light=Shape("Partícula",Vector2.zero,1,1,i%5==0?"FFF5BF":palettes[n-1],i%5==0?3:-3);
            light.sprite=n==5?flake:n==1 || n==2 || n==9 ? petal : n==6 || n==8 ? prism : halo;
            motes[i]=light;
        }
        gateLight=Shape("Resplandor de salida",gate.transform.position,4,4,palettes[n-1],-2);
        gateLight.sprite=halo;
        sealIcon=Shape("Sello listo",default,.5f,.5f,"FFDD71",4);
        sealIcon.sprite=prism;
        scenery[0]=scenery[1]=scenery[2]=null;
        clockwork=null;
        if(plan!=null) {
            landmarks.Clear(); ornaments.Clear();
            AtlasLandscape(); return;
        }
        // The guardian has her own trees and light. Mine props would mask the forest
        // and their isolated 2D light leaves the other sorting layers unlit.
        if(Grove) { landmarks.Clear(); ornaments.Clear(); return; }
        PlaceLandmarks();
        PlaceDecorations();
        if(s.bonus>0 || Cathedral) return;
        if(n==1) {
            scenery[0]=Decorate("Cerezo oeste",new Vector2(targets[0].x-1,targets[0].y-1.2f),5.4f,tree,-4);
            scenery[1]=Decorate("Cerezo este",new Vector2(exit+1.6f,finishHeight),6.2f,tree,-4);
            scenery[2]=Decorate("Balcón",new Vector2(6.8f,targets[1].y-1.1f),3.4f,tree,-5);
        }
        if(n==4 || n==6 || n==8 || n==10) {
            var circle=Shape("Astrolabio",new Vector2(n==10?exit:0,n==10?4:3),6,6,palettes[n-1],-8);
            circle.sprite=dial; clockwork=circle.transform;
        }
    }
    void AnimateScenery()
    {
        int n=s.levelId;
        float time=s.weatherTime;
        if(plan!=null) UpdateAtlasArt(time);
        AnimateLandmarks(time);
        AnimateDecorations(time);
        var cam=transform.position;
        float w=view.orthographicSize*view.aspect*2+1,h=view.orthographicSize*2+1;
        for(int i=0;i<motes.Length;i++) {
            float layer=.45f+.13f*(i%5);
            float t=time*(.45f+.17f*(i%7));
            float x=i*2.31f,y=i*1.74f;
            float roll=t*50+i;
            switch(n) {
                case 1: x+=t*.65f+Mathf.Sin(t); y-=t*.75f; break;
                case 2: x-=t*1.9f; y+=Mathf.Sin(t*2+i); break;
                case 3: x+=Mathf.Sin(t*3)*.35f; y+=2.4f*t; break;
                case 4: x+=Mathf.Sin(t)*2; y+=Mathf.Cos(t); break;
                case 5: x+=t*.6f+Mathf.Cos(t); y-=t*1.8f; break;
                case 6: x+=Mathf.Cos(t*.65f); y+=Mathf.Sin(t); break;
                case 7: x+=Mathf.Cos(t*1.5f); y+=t*.8f+Mathf.Sin(t*2); break;
                case 8: x+=t*2; y+=Mathf.Sin(t+i)*.35f; break;
                case 9: x+=Mathf.Sin(t)*.3f; y+=t*3; roll=90; break;
                case 10: if(Cathedral) { y+=t*2; x+=Mathf.Sin(t); break; } x+=Mathf.Cos(t+i)*2; y+=Mathf.Sin(t+i)*2; break;
            }
            var tr=motes[i].transform;
            tr.position=new Vector3(cam.x+Mathf.Repeat(x-cam.x*layer,w)-w/2,
                cam.y+Mathf.Repeat(y-cam.y*layer,h)-h/2,0);
            tr.rotation=Quaternion.Euler(0,0,roll);
            float size=layer*(.10f+.05f*Mathf.Sin(t*3+i));
            tr.localScale=new Vector3(size*(n==9?2:1),size*(n==5?1:.7f),1);
        }
        for(int i=0;i<sunbeams.Length;i++) {
            var beam=sunbeams[i];
            float drift=Mathf.Sin(time*.24f+i*7+cam.x*.07f);
            beam.transform.position=new Vector3(cam.x+w*((i-1.5f)*.29f+.06f*drift),cam.y,0);
            beam.transform.localScale=new Vector3(h*(i%2==0?.44f:.88f),h*1.55f,1);
            Color tint=beam.color;
            tint.a=.085f+.032f*drift;
            beam.color=tint;
        }
        if(clockwork) clockwork.localRotation=Quaternion.Euler(0,0,n==4?23*Mathf.Sin(time):time*7);
        for(int j=0;j<scenery.Length;j++) if(scenery[j]) {
            float lean=Mathf.Sin(time*.95f+j)*1.25f;
            scenery[j].rotation=Quaternion.Euler(0,0,lean);
        }
        gateLight.transform.localScale=Vector3.one*(3.7f+.7f*Mathf.Sin(time*2.5f));
        for(int i=0;i<party;i++) AnimatePlayer(i);
    }
}
