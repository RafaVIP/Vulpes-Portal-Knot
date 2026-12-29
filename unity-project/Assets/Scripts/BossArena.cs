using UnityEngine;

public partial class KnotGame
{
    const int EnterArena=2;
    const float BridgeWidth=22;
    Sprite quarantine,alarmVortex;
    SpriteRenderer gateCore;
    readonly SpriteRenderer[] lanterns=new SpriteRenderer[2];
    bool announcedVictory;

    void PlaceArena()
    {
        if(Cathedral) { PlaceCathedral(); return; }
        if(Grove) { PlaceGrove(); return; }
        exit=8.3f;
        finishHeight=0;
        Rock(0,0,BridgeWidth);
        var floor=surfaces[0];
        floor.tile.enabled=false;
        // The illustrated deck is 67% of the way down the image.
        if(!quarantine) quarantine=Illustration("Quarantine");
        float height=BridgeWidth/quarantine.bounds.size.x;
        var bridge=Decorate("Puente de cuarentena",Vector2.down*(height*.33f),height,quarantine,-5);
        EquipBridge(bridge.GetComponent<SpriteRenderer>());
        for(int j=0;j<2;j++) {
            float side=j==0?-1:1;
            var light=lanterns[j]=Shape("Farol de peste",new Vector2(side*8.2f,3.77f),2,2,"BCFF51",-4);
            light.sprite=halo;
            var wall=Shape("Límite del puente",new Vector2(side*10.45f,4),.32f,10,"FFFFFF");
            wall.enabled=false;
            wall.gameObject.AddComponent<BoxCollider2D>();
        }
        gate=Shape("Salida de cuarentena",new Vector2(exit,1.5f),2.6f,3,"FFFFFF",-2);
        gate.sprite=arch;
        announcedVictory=false;
    }

    public enum ExitStage { Dark, Ready, Crossing, Boss }
    public static ExitStage GateStage(GameState state)
    {
        if(state.transition==EnterArena && state.elapsed>=PunchDuration) return ExitStage.Boss;
        if(state.transition>0 && state.elapsed>=.58f || state.bonus>0 || state.campaignComplete) return ExitStage.Crossing;
        return state.transition>=0 && Rules.ExitOpen(state)?ExitStage.Ready:ExitStage.Dark;
    }
    SpriteRenderer sealIcon;
    void DrawGate()
    {
        var stage=GateStage(s);
        bool open=!Fracturing && (stage==ExitStage.Crossing || stage==ExitStage.Boss);
        bool alarm=stage==ExitStage.Boss;
        bool ready=stage==ExitStage.Ready;
        float breath=.5f+.5f*Mathf.Sin(s.weatherTime*4);
        sealIcon.enabled=ready;
        if(ready) {
            sealIcon.transform.position=gate.transform.position+Vector3.up*(1.85f+.19f*breath);
            sealIcon.transform.localScale=Vector3.one*(.48f+.16f*breath);
            gateLight.transform.localScale=Vector3.one*(3.5f+breath);
        }
        gate.enabled=true;
        gateCore.enabled=open;
        gateLight.enabled=ready || open;
        gate.color=Ink(open?"5FE7AD":"675673");
        gateCore.color=Color.white;
        if(alarm) {
            float t=PassageTime;
            float pulse=.5f+.5f*Mathf.Sin(t*16);
            gate.color=Color.Lerp(Ink("FF1639"),Ink("FFB449"),pulse);
            gateLight.color=Ink("FF1A31");
            gateLight.transform.localScale=Vector3.one*(5+2*pulse+t*2);
            gate.transform.localScale=Vector3.one*(3+.4f*pulse+t*.65f);
            if(!alarmVortex) alarmVortex=Effect(160,160,(x,y)=>{
                var p=new Vector2(x-80,y-80)/80;
                float r=p.magnitude;
                float swirl=.5f+.5f*Mathf.Cos(4*Mathf.Atan2(p.y,p.x)+14*r);
                var c=Color.Lerp(Ink("5B0024"),Ink("FF302B"),swirl);
                c=Color.Lerp(c,Ink("FFDC7E"),Mathf.Pow(swirl,6));
                c.a=Mathf.Clamp01((1-r)*18);
                return c;
            });
            gateCore.sprite=alarmVortex;
            gateCore.transform.localRotation=Quaternion.Euler(0,0,t*300);
        }
        if(ready) {
            gate.color=Color.Lerp(Ink("EEA638"),Ink("FFF5AD"),breath);
            gateLight.color=new Color(1,.65f,.12f,.46f+.31f*breath);
            if(s.arena && !Cathedral && !Grove) BridgeActivity(false);
            return;
        }
        if(!s.arena) {
            if(!alarm) gateLight.color=Ink("53DEFF");
            return;
        }
        if(Cathedral || Grove) {
            gateLight.color=Ink("FFF295");
            gate.color=Ink(open?"FFDF79":"665166");
            if(open && !announcedVictory) { announcedVictory=true; Tone(1.65f); }
            return;
        }
        BridgeActivity(false);
        for(int j=0;j<2;j++) {
            lanterns[j].transform.localScale=Vector3.one*(1.85f+.24f*Mathf.Sin(s.time*5+j));
            lanterns[j].color=open?Ink("57E6FF"):Ink("BAF543");
        }
        if(open && !announcedVictory) { announcedVictory=true; Tone(2.1f); }
        gateLight.color=Ink("43FFD9");
        gateCore.color=Ink("7EFFE4");
    }

    void ArenaCut()
    {
        float t=PassageTime;
        float bars=Mathf.SmoothStep(0,1,t/.33f)*uiHeight*.105f;
        Box(new Rect(0,0,uiWidth,uiHeight),"7C0919",.19f+.12f*Mathf.Sin(t*16));
        Box(new Rect(0,0,uiWidth,bars),"08051A");
        Box(new Rect(0,uiHeight-bars,uiWidth,bars),"08051A");
        Box(new Rect(0,0,uiWidth,uiHeight),"08051A",Mathf.SmoothStep(0,1,(t-1.38f)/.69f));
        if(t<.34f) return;
        TextAt(new Rect(0,uiHeight*.77f,uiWidth,52),s.levelId==10?"Messifer   ·   La noche del ruido":s.levelId==7?"Madremonte   ·   El nudo del olvido":"El Médico de la Peste",33,"FFBD89",true,true);
        TextAt(new Rect(0,uiHeight-bars,uiWidth,bars),s.levelId==10?"M O N S E R R A T E     ·     9   M A R   1 6 8 7":s.levelId==7?"B O S Q U E    D E    L A    M E M O R I A":"Z O N A   D E   C U A R E N T E N A",13,"FF7888",true);
    }
}
