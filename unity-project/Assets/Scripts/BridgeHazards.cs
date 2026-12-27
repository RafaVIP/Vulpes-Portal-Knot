using UnityEngine;

public partial class KnotGame
{
    Material normalSky,cranes,bridgeFlow;
    Sprite ore,alertIcon;
    bool crushing;
    SpriteRenderer boulder,warningRing,warningBeam,alert;
    readonly SpriteRenderer[] gravel=new SpriteRenderer[9];
    const float DropPeriod=6.75f, FallDuration=.83f;

    void PrepareOre()
    {
        if(!ore) ore=Effect(128,128,(x,y)=>{
            Vector2 p=new Vector2(x-64,y-64)/64;
            float a=Mathf.Atan2(p.y,p.x);
            float r=p.magnitude+.065f*Mathf.Sin(7*a)+.04f*Mathf.Cos(3*a);
            if(r>.88f) return Color.clear;
            if(r>.8f) return Ink("FFAB3D");
            float grit=Mathf.PerlinNoise(x*.16f,y*.16f);
            float cut=Mathf.Floor((.53f-.44f*p.y-.28f*p.x+.2f*grit)*5)/5;
            float seam=Mathf.Abs(Mathf.Sin(4*a+grit+r*3));
            if(seam<.12f && r>.26f) return Ink("FF782B");
            return Color.Lerp(Ink("190F26"),Ink("D37837"),cut);
        });
    }

    void EquipBridge(SpriteRenderer deck)
    {
        if(!bridgeFlow) {
            var shader=Resources.Load<Shader>("Foundry");
            bridgeFlow=new Material(shader);
            cranes=new Material(shader);
            cranes.SetFloat("_Distant",1);
        }
        deck.sharedMaterial=bridgeFlow;
        if(!thorns) Stonework();
        for(int i=0;i<2;i++) {
            float x=i==0?-3.25f:4.1f;
            Rock(x,1.55f,2.65f);
            AddSpikes(Vector2.right*x);
        }
        PrepareOre();
        boulder=Shape("Mineral incandescente",default,1.12f,1.12f,"FFFFFF",7);
        boulder.sprite=ore;
        warningRing=Shape("Impacto",default,1.75f,.32f,"FF5A24",6);
        crushing=false;
        if(!alertIcon) alertIcon=Effect(96,96,(x,y)=>{
            float u=Mathf.Abs(x-48),v=Mathf.Abs(y-48);
            if(u+v>46) return Color.clear;
            if(u+v>39) return Ink("FFE69C");
            if(u<5 && (y>21 && y<54 || y>60 && y<70)) return Color.white;
            return Ink("BD2217");
        });
        alert=Shape("Alerta de desprendimiento",default,.72f,.72f,"FFFFFF",8);
        alert.sprite=alertIcon;
        warningBeam=Shape("Zona de caída",default,1.8f,6,"FF651D",5);
        for(int i=0;i<gravel.Length;i++) {
            var chip=gravel[i]=Shape("Escoria",default,.2f,.2f,"FFFFFF",7);
            chip.sprite=ore;
        }
    }

    public static float BridgeSpikes(float time,int lane)
    {
        float u=Mathf.Repeat(time+lane*2.6f,5.2f);
        return .08f+.79f*Mathf.SmoothStep(0,1,Mathf.Min(u-3,4.9f-u)/.36f);
    }

    // All peers derive the same trajectory from the replicated weather clock.
    public static Vector2 OrePosition(float time,out float age)
    {
        int cycle=Mathf.FloorToInt(time/DropPeriod);
        age=time-cycle*DropPeriod-3.55f;
        bool right=cycle%2==0;
        float u=Mathf.Clamp01(age/FallDuration);
        float start=right?6.45f:1.36f;
        float target=right?6.45f:((cycle%4==1)?-.65f:1.85f);
        return new Vector2(Mathf.Lerp(start,target,u),Mathf.Lerp(right?5.76f:5.4f,.32f,u*u));
    }

    void BridgeActivity(bool simulate)
    {
        float t=s.weatherTime;
        var p=OrePosition(t,out float age);
        bool falling=!Full && age>=0 && age<FallDuration;
        if(simulate) {
            if(!falling) return;
            for(int i=0;i<party;i++) {
                var d=bodies[i].position-p;
                if(Mathf.Abs(d.x)<.7f && Mathf.Abs(d.y)<.93f) Damage(i,d.x<0?-1:1);
            }
            return;
        }
        bridgeFlow.SetFloat("_Clock",t);
        cranes.SetFloat("_Clock",t);
        warningBeam.sprite=shaft;
        warningRing.sprite=dial;
        if(crushing && !falling && !Full) Tone(.42f);
        crushing=falling;
        boulder.enabled=falling;
        boulder.transform.position=p;
        boulder.transform.rotation=Quaternion.Euler(0,0,-age*390);
        var impact=OrePosition(t-age+FallDuration,out _);
        bool alarm=!Full && age>=-1.45f && age<FallDuration;
        warningRing.enabled=warningBeam.enabled=alarm;
        warningRing.transform.position=new Vector2(impact.x,.09f);
        warningBeam.transform.position=new Vector2(impact.x,3);
        float pulse=.5f+.5f*Mathf.Sin(t*19);
        alert.enabled=alarm && age<.44f;
        alert.transform.position=new Vector2(impact.x,1.18f+.15f*pulse);
        warningRing.transform.localScale=new Vector3(1.8f,.55f,1);
        warningRing.color=new Color(1,.24f+.65f*pulse,.14f);
        warningBeam.color=new Color(1,.42f,.04f,.53f+.42f*pulse);
        float v=(age-FallDuration)/.55f;
        for(int j=0;j<gravel.Length;j++) {
            var chip=gravel[j];
            chip.enabled=!Full && v>=0 && v<1;
            if(!chip.enabled) continue;
            chip.transform.position=impact+new Vector2((j-4)*.48f*v,(3+j%4)*v*(1-v));
            chip.transform.localScale=Vector3.one*(.34f*(1-v));
        }
    }
}
