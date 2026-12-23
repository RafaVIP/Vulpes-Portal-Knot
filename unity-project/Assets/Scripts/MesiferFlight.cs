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
        return Vector2.Lerp(a,b,Mathf.SmoothStep(0,1,u))+Vector2.up*(2.85f*Mathf.Sin(Mathf.PI*u));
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

    void SetFlightArt()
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
        rigRoot.position=new Vector2(f.pos.x,f.pos.y-.84f+.075f*Mathf.Sin(wingPhase-1.35f));
        rigRoot.Rotate(0,0,-bank*1.05f);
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
