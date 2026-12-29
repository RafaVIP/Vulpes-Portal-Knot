using UnityEngine;

public partial class KnotGame
{
    const int Airborne=5, Descending=6;
    const float Crossing=1.65f;
    readonly Sprite[] flightArt=new Sprite[4];
    readonly SpriteRenderer[] pinions=new SpriteRenderer[4];
    SpriteRenderer demonHead;
    Material roseFire,hairSilk;
    float wingPhase,airLift,neckAngle,bank,lastBossX;

    public static Vector2 FlightPath(Vector2 a,Vector2 b,float progress)
    {
        float u=Mathf.Clamp01(progress);
        return Vector2.Lerp(a,b,Mathf.SmoothStep(0,1,u))+Vector2.up*(Mathf.Min(2.85f,6.7f-Mathf.Max(a.y,b.y))*Mathf.Sin(Mathf.PI*u));
    }

    void PatrolSky(Foe f,float dt)
    {
        f.timer+=dt;
        float u=f.timer;
        float x=Mathf.Lerp(f.start.x,5.9f*Mathf.Sin(u*.86f),Mathf.SmoothStep(0,1,u/1.65f));
        float y=Mathf.Lerp(f.start.y,3.08f+.47f*Mathf.Sin(2*u),Mathf.SmoothStep(0,1,u/.76f));
        f.pos=new Vector2(x,y);
        s.AdvanceWave();
    }

    readonly SpriteRenderer[,] boots=new SpriteRenderer[2,3];
    Sprite greave,shoe;
    float gait,walking;
    void MakeBoots()
    {
        gait=walking=0;
        if(!greave) {
            var shadow=Ink("180F21"); var steel=Ink("824658");
            var copper=Ink("995033"); var rim=Ink("FFDC98");
            greave=Effect(128,192,(x,y)=>{
                float u=(x-63.5f)/64,v=(y+.5f)/192;
                float d=Mathf.Abs(u);
                float width=.82f-.28f*v+.13f*Mathf.Sin(Mathf.PI*v*1.8f);
                if(d>width || v<.08f*d*d || v>.99f-.08f*d*d) return Color.clear;
                float shine=Mathf.Exp(-12*(u+.3f)*(u+.3f));
                float trim=v+.16f*d;
                if(d>width-.073f || Mathf.Abs(trim-.24f)<.031f || Mathf.Abs(trim-.37f)<.014f || v>.85f && v<.9f)
                    return Color.Lerp(copper,rim,shine+.15f);
                return Color.Lerp(shadow,steel,shine*(.72f+.21f*Mathf.Cos(23*trim)));
            });
            shoe=Effect(192,112,(x,y)=>{
                float u=(x+.5f)/192,v=(y+.5f)/112;
                float top=.06f+.56f*Mathf.SmoothStep(0,1,(u-.36f)/.46f)-.045f*Mathf.SmoothStep(0,1,(u-.83f)/.17f);
                float bottom=.94f-.18f*Mathf.Pow(u,7);
                if(v<top || v>bottom || u<.05f+.09f*(v-.5f)*(v-.5f)) return Color.clear;
                float gleam=.5f+.5f*Mathf.Sin(15*u-4*v);
                if(v>bottom-.06f || v<top+.065f || Mathf.Abs(u-.62f+.25f*v)<.028f) return Color.Lerp(copper,rim,gleam);
                return Color.Lerp(shadow,steel,gleam*.8f);
            });
        }
        for(int j=0;j<2;j++) for(int k=0;k<3;k++) {
            var sr=boots[j,k]=Shape("Armadura",default,1,1,"FFFFFF",4);
            sr.sprite=k==2?shoe:greave;
            sr.transform.SetParent(rigRoot,false);
        }
    }

    void StepRig(Foe f,float dx,float dt,Color tint)
    {
        bool step=f.cycle==Patrol && !f.Warded && f.hp>0;
        walking=Mathf.MoveTowards(walking,step && Mathf.Abs(dx)>.001f?1:0,dt*6);
        if(step) gait+=Mathf.Abs(dx)*Mathf.PI/.79f;
        float floor=1-airLift;
        float sway=Mathf.Cos(gait)*walking;
        float rise=.095f*Mathf.Abs(Mathf.Sin(gait))*walking;
        rigRoot.position+=Vector3.up*rise;
        rigRoot.Rotate(0,0,3*sway);
        // Keep the collar at the shoulders while lifting the hem clear of the boots.
        var coat=limbs[0].transform;
        coat.localScale=new Vector3(1,1-.22f*floor,1);
        coat.localPosition=new Vector2(.012f*sway,.15f*floor);
        coat.localRotation=Quaternion.Euler(0,0,3*sway);
        float forward=-Mathf.Sign(turn);
        for(int j=0;j<2;j++) {
            float sign=j==0?1:-1;
            float liftFoot=Mathf.Max(0,sign*Mathf.Sin(gait))*walking;
            float spread=Mathf.Lerp(.34f,.04f,walking);
            var hip=(Vector2)rigRoot.TransformPoint(new Vector2(-sign*.038f,.29f));
            var ankle=new Vector2(f.pos.x+forward*sign*(spread-.47f*sway),f.pos.y-BossFoot+.14f+.28f*liftFoot);
            ankle=Vector2.Lerp(ankle,(Vector2)rigRoot.position+new Vector2(sign*.13f-forward*.18f,.31f+.07f*sign),airLift);
            var knee=Vector2.Lerp(hip,ankle,.49f)+new Vector2(forward*(.08f+.21f*liftFoot),0);
            limbs[j+1].transform.Rotate(0,0,-sign*24*sway);
            for(int k=0;k<3;k++) {
                var sr=boots[j,k];
                var legTint=tint;
                legTint.a*=Mathf.SmoothStep(0,1,(floor-.08f)/.38f);
                sr.color=legTint;
                sr.enabled=legTint.a>.001f;
                var tr=sr.transform;
                if(k==2) {
                    tr.position=ankle+new Vector2(forward*.085f,0);
                    tr.rotation=Quaternion.Euler(0,0,-forward*liftFoot*24);
                    tr.localScale=new Vector3(-.071f,.076f/Mathf.Max(.8f,1-.13f*bend),1);
                } else {
                    Vector2 a=k==0?hip:knee,b=k==0?knee:ankle;
                    tr.position=(a+b)*.5f;
                    tr.rotation=Quaternion.Euler(0,0,Bearing(b-a)+90);
                    tr.localScale=new Vector3(.084f,((b-a).magnitude+.16f)/rigRoot.lossyScale.y,1);
                }
            }
        }
    }

    void LoadFlightArt()
    {
        if(!flightArt[0]) {
            var tex=Resources.Load<Texture2D>("MesiferFlight");
            Sprite Region(int x,int y,int w,int h,int px,int py,float ppu) =>
                Sprite.Create(tex,new Rect(x,1254-y-h,w,h),new Vector2((px-x)/(float)w,1-(py-y)/(float)h),ppu,0,SpriteMeshType.FullRect);
            flightArt[0]=Region(60,0,525,599,284,547,1600);
            flightArt[1]=Region(616,0,638,620,660,300,1220);
            flightArt[2]=Region(60,602,530,652,316,1248,920);
            flightArt[3]=Region(630,621,624,633,668,665,1180);
            roseFire=new Material(Resources.Load<Shader>("RoseFire"));
            hairSilk=new Material(Resources.Load<Shader>("BossSilk"));
            hairSilk.SetFloat("_Hair",1);
        }
    }
    void SetFlightArt()
    {
        LoadFlightArt();
        MakeBoots();
        wingPhase=airLift=neckAngle=bank=0;
        lastBossX=s.foes[0].pos.x;
        demonHead=Shape("Mirada",default,1,1,"FFFFFF",6);
        demonHead.sprite=flightArt[0];
        demonHead.transform.SetParent(rigRoot,false);
        for(int i=0;i<4;i++) {
            var wing=pinions[i]=Shape("Ala",default,1,1,"FFFFFF",1+i/2);
            wing.sprite=flightArt[1];
            wing.transform.SetParent(rigRoot,false);
        }
        limbs[0].sprite=flightArt[2];
        limbs[0].sharedMaterial=normalSky;
        limbs[5].sprite=flightArt[3];
        limbs[5].sharedMaterial=hairSilk;
        limbs[5].sortingOrder=3;
    }

    void FlyRig(Foe f,float dt,Color tint)
    {
        float time=s.weatherTime;
        float velocity=dt>0?Mathf.Clamp((f.pos.x-lastBossX)/dt,-11,11):0;
        lastBossX=f.pos.x;
        bank=Mathf.Lerp(bank,velocity,1-Mathf.Exp(-dt*7));
        float facingSide=Mathf.Sign(turn);
        rigRoot.position=new Vector2(f.pos.x,f.pos.y-.84f+.075f*airLift*Mathf.Sin(wingPhase-1.35f));
        rigRoot.Rotate(0,0,-bank*1.05f);
        StepRig(f,velocity*dt,dt,tint);
        var head=demonHead.transform;
        head.localPosition=new Vector2(-.009f,.692f);
        var player=s.position[0];
        if(party==2 && (s.position[1]-f.pos).sqrMagnitude<(player-f.pos).sqrMagnitude) player=s.position[1];
        float pitch=Mathf.Atan2(head.position.y-player.y,Mathf.Abs(player.x-f.pos.x)+1.2f)*Mathf.Rad2Deg;
        neckAngle=Mathf.Lerp(neckAngle,Mathf.Clamp(.42f*pitch-7,-13,26)+bend*12,1-Mathf.Exp(-dt*7));
        head.localRotation=Quaternion.Euler(0,0,neckAngle);
        demonHead.color=tint;
        var hair=limbs[5].transform;
        hair.localPosition=(Vector2)head.localPosition+new Vector2(.038f,.103f);
        hair.localRotation=Quaternion.Euler(0,0,7+12*airLift+6*Mathf.Sin(time*3)-bank*facingSide*1.4f);
        hairSilk.SetFloat("_Clock",time);
        hairSilk.SetFloat("_Power",airLift+Mathf.Abs(bank)*.08f);
        roseFire.SetFloat("_Clock",time);
        for(int j=0;j<4;j++) {
            bool small=j>1;
            var wing=pinions[j];
            float side=j%2==0?-1:1;
            float phase=wingPhase-(small?.72f:0);
            float beat=Mathf.Sin(phase)+.15f*Mathf.Sin(2*phase);
            float scale=(small?.65f:1)*(1-.3f*bend);
            wing.color=tint;
            var tr=wing.transform;
            tr.localPosition=new Vector2(.038f*side,(small?.51f:.6f)-.057f*bend);
            tr.localRotation=Quaternion.Euler(0,0,side*((small?-33:-8)+(9+27*airLift)*beat+lift*9-17*bend));
            tr.localScale=new Vector3(side*scale*(.89f+.12f*Mathf.Cos(phase)),scale*(.93f+.13f*beat),1);
        }
    }
}
