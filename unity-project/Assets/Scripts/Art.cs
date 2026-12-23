using UnityEngine;

public partial class KnotGame
{
    readonly Sprite[] cast = new Sprite[3];
    Sprite crystal, arch, halo, heart;
    SpriteRenderer sky;
    AudioSource music, chime;
    AudioClip bell;
    int oldNodes, oldTension;
    bool muted;

    Sprite Paint(int w,int h,System.Func<int,int,Color> pixel)
    {
        var texture=new Texture2D(w,h,TextureFormat.RGBA32,false){filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
        for(int y=0;y<h;y++) for(int x=0;x<w;x++) texture.SetPixel(x,y,pixel(x,h-1-y));
        texture.Apply(false,true);
        return Sprite.Create(texture,new Rect(0,0,w,h),Vector2.one*.5f,h,0,SpriteMeshType.FullRect);
    }
    void InitArt()
    {
        cast[0]=Illustration("Fox");
        cast[1]=Illustration("Panda");
        cast[2]=Illustration("Penguin");
        tree=Illustration("Tree");
        shrine=Illustration("Shrine");
        island=Illustration("Island");
        messifer=Illustration("Messifer");
        horizons[0]=Illustration("Sanctuary");
        horizons[4]=Illustration("Ice");
        horizons[9]=Illustration("Eclipse");
        for(int n=2;n<=9;n++) if(n!=5) horizons[n-1]=Illustration("Sky"+n);
        heart=Paint(48,48,(x,y)=>{
            float u=(x-23.5f)/19f, v=(24-y)/18f+.1f;
            float r=u*u+v*v-1;
            float edge=r*r*r-u*u*v*v*v;
            if(edge>0) return Color.clear;
            if(edge>-.025f) return Ink("FFE5CE");
            if((x-14)*(x-14)+(y-10)*(y-10)<10) return Color.white;
            return Color.Lerp(Ink("FF7594"),Ink("D8174C"),y/44f);
        });
        crystal=Paint(18,18,(x,y)=>x<2||y<2||x>15||y>15?Color.white:x+y<15?Ink("FFD865"):Ink("EF8148"));
        arch=Effect(256,384,(x,y)=>{
            float r=Mathf.Sqrt(Mathf.Pow((x-127.5f)/112f,2)+Mathf.Pow((y-191.5f)/181f,2));
            if(r>1) return Color.clear;
            if(r>.89f || r<.75f && r>.71f) return Color.white;
            return new Color(.4f,.2f,.7f,.46f);
        });
        halo=Effect(192,192,(x,y)=>new Color(1,1,1,Mathf.Pow(Mathf.Clamp01(1-Vector2.Distance(new Vector2(x,y),Vector2.one*96)/96),2)));
        {
            sky=new GameObject("Santuario").AddComponent<SpriteRenderer>();
            sky.transform.SetParent(transform);
            sky.sprite=horizons[0];
            sky.sortingOrder=-50;
            normalSky=sky.sharedMaterial;
        }
        gameObject.AddComponent<AudioListener>();
        music=gameObject.AddComponent<AudioSource>();
        music.clip=Resources.Load<AudioClip>("Umbral"); music.loop=true; music.volume=.48f;
        chime=gameObject.AddComponent<AudioSource>();
        bell=Resources.Load<AudioClip>("Bell");
        StartCoroutine(PlayWhenReady());
    }
    System.Collections.IEnumerator PlayWhenReady()
    {
        music.clip.LoadAudioData(); bell.LoadAudioData();
        while(music.clip.loadState==AudioDataLoadState.Loading) yield return null;
        if(music.clip.loadState==AudioDataLoadState.Loaded) music.Play();
    }
    void Tone(float pitch)
    {
        if(bell.loadState!=AudioDataLoadState.Loaded) return;
        chime.pitch=pitch;
        chime.PlayOneShot(bell,.32f);
    }
    void Ambience()
    {
        if(sky) {
            if(!playing) sky.sprite=horizons[practice?page-1:0];
            sky.sharedMaterial=playing && s.arena ? cranes : normalSky;
            // Allow exactly the camera drift plus a small overscan margin.
            float height=Mathf.Max(2*view.orthographicSize+1,
                (2*view.orthographicSize*view.aspect+2.1f)/sky.sprite.bounds.size.x);
            sky.transform.localScale=Vector3.one*height;
            sky.transform.localPosition=new Vector3(-Mathf.Clamp(transform.position.x*.04f,-1,1),-.45f*Mathf.Sin(transform.position.y*.15f),12);
            sky.color=playing && s.bonus>0 ? Ink("FFA3E5") : playing ? Color.white : Ink("877698");
        }
        music.pitch=!playing?1:s.transition==EnterArena?Mathf.Lerp(1,.52f,s.elapsed):s.arena && !Full?.87f:s.bonus>0?1.25f:1;
        if(!playing) return;
        int tension=solo || s.portalProtection>0?0:Rules.Tension(Vector2.Distance(s.position[0],s.position[1]),tuning);
        if(s.nodes>oldNodes) Tone(1.5f);
        else if(tension>oldTension) Tone(.55f);
        oldNodes=s.nodes; oldTension=tension;
    }
}
