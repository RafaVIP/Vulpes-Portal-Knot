using UnityEngine;

public partial class KnotGame
{
    Sprite shrine,tree,island,messifer;
    readonly Sprite[] horizons=new Sprite[3];
    readonly Transform[] motes=new Transform[70];
    readonly Vector3[] origins=new Vector3[70];
    readonly bool[] left={false,true};

    static Sprite Illustration(string key)
    {
        var t=Resources.Load<Texture2D>(key);
        return Sprite.Create(t,new Rect(0,0,t.width,t.height),Vector2.one*.5f,t.height,0,SpriteMeshType.FullRect);
    }
    void Decorate(string id,Vector2 foot,float size,Sprite sprite,int order)
    {
        var sr=Shape(id,foot+Vector2.up*size*.5f,size,size,"FFFFFF",order);
        sr.sprite=sprite;
    }
    void Landscape()
    {
        int biome=s.levelId switch {5 or 7=>1,3 or 6 or 9 or 10=>2,_=>0};
        sky.sprite=horizons[biome];
        for(int i=0;i<motes.Length;i++) {
            float size=.018f+.013f*(i%4);
            origins[i]=new Vector3((i*17.17f)%42-15,Mathf.Sin(i*77)*7+4,0);
            var light=Shape("Lucero",origins[i],size*3,size*3,i%3==0?"FFD981":"F9CAFF",2);
            light.sprite=halo; motes[i]=light.transform;
        }
        if(s.bonus>0) return;
        if(biome==0) Decorate("Cerezo oeste",new Vector2(targets[0].x-1,targets[0].y-1.2f),5.4f,tree,-4);
        if(biome==0) Decorate("Cerezo este",new Vector2(exit+1.6f,finishHeight),6.2f,tree,-4);
        if(biome==0) Decorate("Balcón",new Vector2(6.8f,targets[1].y-1.1f),3.4f,tree,-5);
    }
    void AnimateScenery()
    {
        for(int i=0;i<motes.Length;i++) {
            float t=s.time*(.6f+.11f*(i%5))+i;
            motes[i].position=origins[i]+new Vector3(Mathf.Sin(t)*.6f,Mathf.Cos(t*.5f),0);
        }
        for(int i=0;i<2;i++) {
            var speed=s.velocity[i];
            if(Mathf.Abs(speed.x)>.15f) left[i]=speed.x<0;
            var art=skins[i].transform;
            skins[i].flipX=left[i];
            float hop=Mathf.Abs(speed.x)>1?Mathf.Abs(Mathf.Sin(s.time*13))*.09f:.018f*Mathf.Sin(s.time*3+i);
            art.localPosition=new Vector3(0,.35f+hop,0);
            art.localRotation=Quaternion.Euler(0,0,Mathf.Clamp(-speed.x*.85f,-12,12));
        }
    }
}
