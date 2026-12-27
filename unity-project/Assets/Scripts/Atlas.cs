using UnityEngine;
using System.Collections.Generic;

public partial class KnotGame
{
    // Each island is defined by its centre, walkable height and width in metres.
    // Routes are listed from the sanctuary outwards. The last island holds the gate.
    public readonly struct Island
    {
        public readonly float x,y,w;
        public readonly int node;
        public Island(float x,float y,float w,int node=-1)
        { this.x=x; this.y=y; this.w=w; this.node=node; }
    }
    public static IReadOnlyList<Island> Layout(int level) => AtlasPlan.Load(level).route;
    readonly List<Vector2> anchors=new();
    readonly SpriteRenderer[] glows=new SpriteRenderer[4];
    float finishHeight;
    void PlaceMap()
    {
        traps.Clear(); anchors.Clear(); surfaces.Clear();
        if(s.arena) { PlaceArena(); return; }
        plan=s.bonus>0?null:AtlasPlan.Load(s.levelId);
        if(plan!=null) { PlaceChapter(); return; }
        Rock(0,0,5.8f);
        exit=16; finishHeight=0;
        if(s.levelId==7) {
            for(int j=1;j<=6;j++) Rock(j*3,j*1.35f,2.35f);
            exit=18; finishHeight=8.1f;
        } else for(int j=1;j<=4;j++) Rock(4*j,j%2,2.6f);
        gate=Shape("Salida",new Vector2(exit,finishHeight+1.5f),3,3,"724183");
        gate.sprite=arch;
        Decorate("Santuario",new Vector2(exit,finishHeight),3.8f,shrine,-1);
    }
    bool At(Vector2 target) => Vector2.Distance(s.position[0],target)<1.75f && (solo || Vector2.Distance(s.position[1],target)<1.75f);
    void PulseNodes()
    {
        if(s.bonus>0 || s.arena) return;
        for(int j=0;j<Count(Rules.Mask(s.levelId));j++) {
            var n=nodes[j];
            n.enabled=glows[j].enabled=(s.nodes&(1<<j))==0;
            float lift=(s.levelId==7 && j==0 || s.levelId==8 && j==1)?1.47f:0;
            n.transform.position=targets[j]+Vector2.up*(lift+.14f*Mathf.Sin(2.4f*s.weatherTime+j));
            glows[j].transform.position=n.transform.position;
            n.transform.rotation=Quaternion.Euler(0,0,45+8*Mathf.Sin(s.weatherTime*2));
        }
    }
}
