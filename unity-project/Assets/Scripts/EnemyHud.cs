using System.Collections.Generic;
using UnityEngine;

public partial class KnotGame
{
    // Work in the same logical pixels as the rest of the HUD, even when the duo zooms out.
    const float PlateHeight=24;
    readonly List<Rect> occupied=new(32);
    GUIStyle creatureLabel;
    readonly GUIContent creatureText=new();

    public static Rect EnemyPlate(Vector2 top,float width,float screenWidth,List<Rect> obstacles,float screenHeight=560)
    {
        float x=Mathf.Clamp(top.x-width*.5f,4,screenWidth-4-width);
        var r=new Rect(x,Mathf.Round(top.y)-PlateHeight-4,width,PlateHeight);
        for(int i=0;i<=obstacles.Count && r.y>=3;i++) {
            bool clear=true;
            foreach(var obstacle in obstacles) {
                if(!r.Overlaps(obstacle)) continue;
                clear=false;
                r.y=obstacle.yMin-PlateHeight-3;
                break;
            }
            if(clear) return r;
        }
        // When there is no space above the head, try beside it, clear of the radar.
        for(int side=-1;side<=1;side+=2) {
            r.x=top.x+(side<0?-width-24:24);
            if(r.xMin<4 || r.xMax>screenWidth-4) continue;
            r.y=Mathf.Max(4,top.y-PlateHeight);
            foreach(var o in obstacles) if(r.Overlaps(o))
                r.x=side<0?o.xMin-width-3:o.xMax+3;
            if(r.xMin<4 || r.xMax>screenWidth-4) continue;
            bool clear=true;
            foreach(var o in obstacles) if(r.Overlaps(o)) {clear=false;break;}
            if(clear) return r;
        }
        // A crowded top edge can block both sides on the same row. Search the
        // nearest free lane below each obstacle, independent of insertion order.
        Rect best=default;
        float distance=float.PositiveInfinity;
        for(int row=-1;row<obstacles.Count;row++) {
            float y=row<0?4:obstacles[row].yMax+3;
            if(y<4 || y+PlateHeight>screenHeight-4) continue;
            for(int side=-1;side<=1;side+=2) {
                r.position=new Vector2(side<0?top.x-24-width:top.x+24,y);
                while(r.xMin>=4 && r.xMax<=screenWidth-4) {
                    bool clear=true;
                    foreach(var o in obstacles) {
                        if(!r.Overlaps(o)) continue;
                        r.x=side<0?o.xMin-width-3:o.xMax+3;
                        clear=false;
                    }
                    if(!clear) continue;
                    float score=(r.center-top).sqrMagnitude;
                    if(score<distance) {best=r; distance=score;}
                    break;
                }
            }
        }
        return best;
    }

    void PaintEnemyPlate(Rect r,string name,float fraction,bool ward=false)
    {
        if(r.width<=0 || fraction<=0) return;
        var tint=ward?"EB92FF":fraction<=.25f?"FF755E":"FFD37D";
        Box(r,InkBlue,.9f,7);
        creatureText.text=name;
        GUI.Label(new Rect(r.x,r.y,r.width,17),creatureText,EnemyStyle());
        float w=Mathf.Min(64,r.width-14);
        var bar=new Rect(r.center.x-w/2,r.y+17,w,4);
        Box(bar,"514055",1,2);
        bar.width=Mathf.Max(2,w*Mathf.Clamp01(fraction));
        Box(bar,tint,1,2);
    }

    GUIStyle EnemyStyle()
    {
        if(creatureLabel==null) {
            creatureLabel=new GUIStyle(GUI.skin.label){fontSize=11,alignment=TextAnchor.MiddleCenter,
                padding=new RectOffset(),wordWrap=false};
            creatureLabel.normal.textColor=Ink(Cream);
        }
        return creatureLabel;
    }

    float Headroom(Threat t,Foe f)
    {
        if(f.memory) return 3;
        if(f.mesifer) return 4.08f;
        if(f.doctor) return 3.08f;
        var sheet=t.sheet;
        if(sheet==null) return 1.04f;
        // Reserve the entire swing envelope instead of following the weapon frame by frame.
        float h=sheet.id switch {
            2 or 11 or 22 or 32=>sheet.Height*1.11f,
            1=>1.64f, // censer chain
            4 or 7 or 13 or 28 or 36 or 41 or 47=>sheet.Height*.72f,
            _=>sheet.Height*.57f
        };
        return f.Stunned(s.time)?Mathf.Max(1.4f,h):h;
    }

    void DrawEnemyHud()
    {
        if(Event.current.type!=EventType.Repaint || paused || lost || chart || s.transition!=0 ||
           s.foes==null || s.foes.Length!=pack.Length) return;
        occupied.Clear();
        occupied.Add(new Rect(0,0,260,plan!=null && !Full && Time.time-objectiveStart<5?80:46));
        occupied.Add(new Rect(uiWidth-(plan!=null?120:148),0,150,plan!=null?160:190));
        if(s.arena && !Grove && !Full) {
            occupied.Add(ArenaBossPanel(s.foes[0],uiWidth,uiHeight));
            if(Cathedral) occupied.Add(ArenaBossHint(uiWidth,uiHeight));
        } else if(GroveFlightPhase) {
            occupied.Add(GroveFlightBar(uiWidth,uiHeight));
            occupied.Add(GroveRootNotice(uiWidth,uiHeight));
        } else if(s.arena || Full) occupied.Add(new Rect(uiWidth/2-196,0,392,s.arena?(solo && !flight?98:156):flight?109:58));
        if(flight) occupied.Add(new Rect(uiWidth/2-78,0,156,51));
        occupied.Add(new Rect(0,uiHeight-190,190,190));
        if(!solo) occupied.Add(new Rect(uiWidth-190,uiHeight-190,190,190));
        Vector2 Project(Vector2 pos) {
            var v=view.WorldToViewportPoint(pos);
            return new Vector2(v.x*uiWidth,(1-v.y)*uiHeight);
        }
        float unit=uiHeight/(2*view.orthographicSize);
        if(Cathedral && s.foes[0].Warded) {
            // Keep summoned creatures' labels off the flying boss and both wings.
            var body=new Rect(0,0,6*unit,5*unit);
            body.center=Project(s.foes[0].pos+Vector2.up*1.5f);
            occupied.Add(body);
        }
        foreach(var bounds in brazierBounds) {
            var area=new Rect(Vector2.zero,bounds.size*unit+Vector2.one*6);
            area.center=Project(bounds.center);
            if(area.xMax>0 && area.xMin<uiWidth && area.yMax>0 && area.yMin<uiHeight)
                occupied.Add(area);
        }
        for(int i=0;i<party;i++) {
            var p=Project(bodies[i].position);
            occupied.Add(new Rect(p.x-.85f*unit,p.y-1.15f*unit,1.7f*unit,1.7f*unit));
        }
        for(int i=0;i<pack.Length;i++) {
            var t=pack[i]; var f=s.foes[i];
            if(f.hp<=0 || f.memory && GroveFlightPhase || s.arena && (f.doctor || f.mesifer)) continue;
            var point=Project(f.pos);
            if(point.x<0 || point.x>uiWidth || point.y<0 || point.y>uiHeight) continue;
            string name=f.memory?"Madremonte":f.mesifer?"Messifer":f.doctor?"Médico de la Peste":
                t.sheet?.name??monsters[(int)t.kind];
            int max=f.memory?MemoryLife:f.mesifer?MesiferLife(party):f.doctor?DoctorLife:
                Cathedral?SummonLife(s.foes[0].wave):CreatureHealth(s.levelId,(int)t.kind,t.sheet?.id??-1);
            creatureText.text=name;
            float width=Mathf.Max(70,Mathf.Ceil(EnemyStyle().CalcSize(creatureText).x)+14);
            point.y-=Headroom(t,f)*unit;
            var plate=EnemyPlate(point,width,uiWidth,occupied,uiHeight);
            if(plate.width<=0) continue;
            occupied.Add(plate);
            PaintEnemyPlate(plate,name,f.hp/max,f.Warded);
        }
    }
}
