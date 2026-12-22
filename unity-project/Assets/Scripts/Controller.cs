using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public partial class KnotGame
{
    const int South=1,East=2,West=4,North=8,L1=16,R1=32,L2=64,R2=128,Select=256,StartKey=512;
#if UNITY_WEBGL && !UNITY_EDITOR
    [System.Runtime.InteropServices.DllImport("__Internal")]
    static extern int KnotPad(int index,[System.Runtime.InteropServices.Out] float[] axes);
#endif
    sealed class Pad
    {
        public int held,pressed;
        public Vector2 stick,look;
        public bool active,connected;

#if UNITY_WEBGL && !UNITY_EDITOR
        readonly float[] axes=new float[4];
#else
        static readonly Gamepad[] seats=new Gamepad[2];
#endif
        public bool Tap(int bit)=>(pressed&bit)!=0;
        public void Poll(int i)
        {
            int mask=0;
            var old=stick; var last=look;
            stick=look=Vector2.zero;
#if UNITY_WEBGL && !UNITY_EDITOR
            mask=KnotPad(i,axes);
            connected=mask>=0;
            if(!connected) mask=0;
            else {
                stick=new Vector2(axes[0],-axes[1]);
                look=new Vector2(axes[2],-axes[3]);
            }
#else
            if(i==0) {
                for(int j=0;j<2;j++) if(seats[j]!=null && !seats[j].added) seats[j]=null;
                foreach(var device in Gamepad.all) {
                    if(device==seats[0] || device==seats[1]) continue;
                    if(seats[0]==null) seats[0]=device;
                    else if(seats[1]==null) seats[1]=device;
                }
            }
            connected=seats[i]!=null;
            if(connected) {
                var g=seats[i];
                stick=g.leftStick.ReadValue(); look=g.rightStick.ReadValue();
                mask=(g.buttonSouth.isPressed?South:0)|(g.buttonEast.isPressed?East:0)|
                    (g.buttonWest.isPressed?West:0)|(g.buttonNorth.isPressed?North:0)|
                    (g.leftShoulder.isPressed?L1:0)|(g.rightShoulder.isPressed?R1:0)|
                    (g.leftTrigger.isPressed?L2:0)|(g.rightTrigger.isPressed?R2:0)|
                    (g.selectButton.isPressed?Select:0)|(g.startButton.isPressed?StartKey:0);
                if(g.dpad.ReadValue().sqrMagnitude>0) stick=g.dpad.ReadValue();
            }
#endif
            if((mask&0xf000)!=0) stick=new Vector2(((mask>>15)&1)-((mask>>14)&1),((mask>>12)&1)-((mask>>13)&1));
            if(stick.sqrMagnitude<.05f) stick=Vector2.zero;
            if(look.sqrMagnitude<.06f) look=Vector2.zero;
            pressed=mask&~held; held=mask;
            active=pressed!=0 || (stick!=Vector2.zero && (stick-old).sqrMagnitude>.006f)
                || (look!=Vector2.zero && (look-last).sqrMagnitude>.006f);
        }
    }
    // Bits 0..3 are abilities, 4 jump, 5 interact and 6 the fox portal.
    public static int XboxActions(int held,bool jumpOnA,bool fox)
    {
        int[] layout=jumpOnA?jumpA:jumpRB;
        int actions=0;
        for(int j=0;j<layout.Length;j++)
            if((held&layout[j])!=0) actions|=1<<j;
        return fox && (held&R2)!=0 ? actions|64 : actions;
    }
    static readonly int[] jumpA={East,North,West,R1,South,L1};
    static readonly int[] jumpRB={South,East,North,West,R1,L1};
    static readonly string[] xboxNames={"B","Y","X","RB","A","LB"};
    static readonly string[] alternateNames={"A","B","Y","X","RB","LB"};
    readonly bool[] useA={true,true};
    bool swapPads;
    string XboxButton(int player,int slot)
    {
        return (useA[player]?xboxNames:alternateNames)[slot];
    }
    int PadIndex(int player) => solo || online ? (pads[0].connected?0:1) : swapPads?1-player:player;
    readonly Pad[] pads={new(),new()};
    readonly Vector2[] aimInput=new Vector2[2];
    bool usingPad,submit,mouseAim;
    int activePad,focus,menuId=-1,mapIndex;
    readonly List<Rect> choices=new();
    Vector2 navHeld;
    float repeatAt;
    Pad Controller=>pads[activePad];
    void DetectDevice()
    {
        bool wasPad=usingPad;
        for(int i=0;i<2;i++) {
            pads[i].Poll(i);
            if(pads[i].active) { usingPad=true; activePad=i; mouseAim=false; }
        }
        if(!Controller.connected || Keyboard.current?.anyKey.wasPressedThisFrame==true) usingPad=false;
        var mouse=Mouse.current;
        if(mouse!=null && (mouse.delta.ReadValue().sqrMagnitude>2 || mouse.leftButton.wasPressedThisFrame || mouse.rightButton.wasPressedThisFrame || mouse.middleButton.wasPressedThisFrame)) {
            usingPad=false; mouseAim=true;
        }
        if(controls && (wasPad!=usingPad || Keyboard.current?.anyKey.wasPressedThisFrame==true)) showXbox=usingPad;
    }
    const string roomChars="ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
    int codeDigit;
    int MenuId=>comparing?9:playing?(chart?1:paused||lost?2:0):choosing?3:controls?4:waiting?5:multiplayer?6:practice?7:8;
    bool Focused(Rect r)=>usingPad && focus<choices.Count && choices[focus]==r;
    bool Accept(Rect r)
    {
        if(!playing || paused || lost) {
            if(Event.current.type==EventType.Repaint && !choices.Contains(r)) choices.Add(r);
            if(submit && Focused(r)) { submit=false; return true; }
        }
        return false;
    }
    void BeginNavigation()
    {
        if(menuId!=MenuId) {
            menuId=MenuId; choices.Clear(); focus=menuId switch {8=>3,7=>6,3=>5,6=>5,4=>0,_=>0}; submit=false;
            navHeld=Controller.stick; repeatAt=Time.unscaledTime+.38f;
        }
        if(Event.current.type==EventType.Repaint) choices.Clear();
    }
    void Navigate()
    {
        submit=false;
        if(!usingPad || menuId!=MenuId || (playing && !paused && !lost)) return;
        var pad=Controller;
        var axis=pad.stick;
        Vector2 d=axis.magnitude<.55f?Vector2.zero:Mathf.Abs(axis.x)>Mathf.Abs(axis.y)?
            Vector2.right*Mathf.Sign(axis.x):Vector2.up*(-Mathf.Sign(axis.y));
        bool step=d!=Vector2.zero && (Vector2.Dot(navHeld,d)<.5f || Time.unscaledTime>=repeatAt);
        if(step) repeatAt=Time.unscaledTime+(navHeld==d?.17f:.36f);
        navHeld=d;
        if(menuId==8 && focus==3 && step && d.x!=0) { SetMode(d.x>0); return; }
        if(chart && FreeExplore) {
            if(step) {
                int dir=d.x+d.y>0?1:-1;
                do mapIndex=(mapIndex+dir+surfaces.Count)%surfaces.Count;
                while(!surfaces[mapIndex].solid.enabled);
                Tone(1.3f);
            }
            if(pad.Tap(South) && surfaces[mapIndex].solid.enabled) {
                destination=surfaces[mapIndex].root; ToggleChart();
            }
            return;
        }
        if(comparing) { submit=pad.Tap(South); return; }
        if(!playing && !waiting && !controls) {
            if(pad.Tap(South) && PointedSkill()>=0) {
                Preview(PointedSkill());
                return;
            }
            if(practice && !choosing && pad.Tap(L1|R1))
                page=(page-1+(pad.Tap(L1)?9:1))%10+1;
            if(PickingPair && pad.Tap(L1|R1)) {
                picker=pad.Tap(L1)?0:1; SelectHero(Rules.Hero(selection,picker));
            }
            if(!multiplayer && pad.Tap(West|North)) Assign((portrait+(pad.Tap(West)?2:1))%3);
        }
        if(menuId==6 && pad.Tap(L2|R2)) {
            code=pad.Tap(L2)?(code.Length>0?code.Substring(0,code.Length-1):""):code;
            if(pad.Tap(R2) && code.Length<6) code+=roomChars[codeDigit];
        }
        if(menuId==6 && pad.Tap(West|North)) codeDigit=(codeDigit+(pad.Tap(West)?roomChars.Length-1:1))%roomChars.Length;
        if(choices.Count==0) return;
        if(focus>=choices.Count) focus=0;
        if(step) {
            float best=float.MaxValue; int next=focus;
            for(int i=0;i<choices.Count;i++) {
                var delta=choices[i].center-choices[focus].center;
                float along=Vector2.Dot(delta,d);
                if(along<1) continue;
                float score=along+2.5f*Mathf.Abs(delta.x*d.y-delta.y*d.x);
                if(score<best) { best=score; next=i; }
            }
            focus=next; Tone(1.1f);
        }
        submit=pad.Tap(South);
    }
    void PadFocus()
    {
        if(!usingPad || Event.current.type!=EventType.Repaint || focus>=choices.Count || chart && FreeExplore) return;
        var r=choices[focus];
        GUI.DrawTexture(new Rect(r.x-3,r.y-3,r.width+6,r.height+6),Texture2D.whiteTexture,
            ScaleMode.StretchToFill,true,0,Ink("71FFFF"),2,10);
        if(!playing && !comparing) TextAt(new Rect(uiWidth*.5f-210,uiHeight-27,420,22),
            practice && !choosing?"LB / RB   Nivel     ·     X / Y   Personaje":multiplayer?"X / Y   Letra "+roomChars[codeDigit]+"    RT   Añadir    LT   Borrar":PickingPair?"LB / RB   Jugador     ·     X / Y   Personaje":"A   Aceptar     ·     B   Volver",12,Cream,true);
    }
}
