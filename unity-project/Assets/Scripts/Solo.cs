using UnityEngine;
using UnityEngine.InputSystem;

public partial class KnotGame
{
    bool solo, flight;
    int party => solo?1:2;
    int Hero(int i) => solo?portrait:Rules.Hero(s.roster,i);
    bool FreeExplore => solo && practice && !ChaseVisible;
    int Slots => FreeExplore?4:Rules.Slots(s.levelId);
    void SoloControls()
    {
        var pad=pads[PadIndex(0)];
        bool tether=(pad.held&layouts[0][PadFlight])!=0;
        bool flyCombo=FreeExplore && tether && pad.Tap(layouts[0][5]);
        if(!flyCombo && swapLeft<=0 && (Tapped(ChangeHero) || pad.Tap(layouts[0][5]))) {
            nextSpirit=(portrait+1)%3;
            swapLeft=.38f;
            Tone(1.55f);
        }
        if(!FreeExplore) return;
        if(Tapped(FlyKey) || flyCombo) {
            flight=!flight;
            bodies[0].bodyType=flight?RigidbodyType2D.Kinematic:RigidbodyType2D.Dynamic;
            bodies[0].linearVelocity=Vector2.zero;
            Tone(flight?1.65f:.9f);
        }
    }
    bool singleMode;
    SavePoint singleSave;
    float slide;
    bool draggingMode;
    void SetMode(bool single)
    {
        if(singleMode==single) return;
        singleMode=single;
        SelectHero(single?soloPortrait:Rules.Hero(selection,picker));
    }
    void ModeBar(Rect r)
    {
        var e=Event.current;
        if(e.type==EventType.MouseDown && e.button==0 && r.Contains(e.mousePosition)) draggingMode=true;
        if(draggingMode && (e.type==EventType.MouseDown || e.type==EventType.MouseDrag || e.type==EventType.MouseUp)) {
            SetMode(e.mousePosition.x>=r.center.x);
            draggingMode=e.type!=EventType.MouseUp;
            e.Use();
        }
        if(e.type==EventType.Repaint) slide=Mathf.MoveTowards(slide,singleMode?1:0,Time.unscaledDeltaTime*6);
        Box(r,InkBlue,.94f,18);
        Box(new Rect(r.x+3+slide*148,r.y+3,148,r.height-6),"A8E9E2",1,16);
        for(int i=0;i<2;i++)
            TextAt(new Rect(r.x+3+i*148,r.y,148,r.height),i==0?"Dúo":"Solitario",15,(slide>.5f)==(i==1)?InkBlue:Cream,true,true);
    }
    void LaunchCampaign(SavePoint resume=null)
    {
        if(resume==null) { OpenBook(); return; }
        solo=singleMode;
        if(solo && resume!=null) SelectHero(Rules.Hero(resume.snapshot.roster,0));
        Play(resume?.snapshot ?? new GameState{levelId=1,arches=arches});
    }
    public const int SecretMap=11;
    public static int CycleMap(int current,int direction) =>
        (current-1+direction+SecretMap)%SecretMap+1;
    public static GameState ExplorationStart(int map,int roster,bool arches) {
        var start=new GameState{levelId=Mathf.Min(map,10),roster=roster,arches=arches};
        if(map!=SecretMap) return start;
        var arena=Rules.ArenaStart(start);
        arena.chase.StartRun(Rules.Hero(roster,0),Rules.Hero(roster,1));
        return arena;
    }
    void StartSolo()
    {
        solo=true;
        Play(ExplorationStart(page,Rules.Pair(portrait,(portrait+1)%3),false));
    }
}
