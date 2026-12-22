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
    static readonly Island[][] atlas={
        // Dawn: two short introductory jumps, with a higher return path.
        new Island[]{new(-5.65f,.9f,3.7f,0),new(-9,2.3f,2),new(-6,3.9f,2.3f),
            new(5.45f,1.1f,3.4f,1),new(9,2.3f,2.6f),new(13,1,4.2f)},
        // Terraces: climb the western switchback and descend the eastern stair.
        new Island[]{new(-5,1,2.5f),new(-8,2.5f,2.6f),new(-4.6f,4,3.2f,0),new(-1,5.4f,2),
            new(5,.3f,3,1),new(9,1.8f,2.4f),new(12,.5f,2),new(16,0,5)},
        // Quarry: a high left ledge and short stepping stones.
        new Island[]{new(-4.8f,1.5f,2),new(-8.2f,3,3,0),new(-5.2f,4.6f,2.4f),
            new(5,1,3.2f,1),new(8.4f,2.6f,2),new(11.5f,4.1f,2),new(15.2f,3,4)},
        // Pendulum: southern haven, northern lookout, and the crystal gallery.
        new Island[]{new(-5,0,3,0),new(-8.6f,1.6f,3),new(-5,3.2f,2.8f),new(-1.6f,4.8f,3,2),
            new(5,1,3,1),new(8.5f,2.6f,2.4f),new(12,1.3f,2),new(16,0,4.5f)},
        // Frost: alternating ledges and a long approach.
        new Island[]{new(-5,1.2f,3),new(-9,2.8f,3.5f,0),new(-5,5,3),new(-1,6,3),
            new(5,1.4f,3.5f,1),new(9,2,3),new(13,1,3),new(18,0,5)},
        // Observatory: three nodes around the central rail.
        new Island[]{new(-5,1.3f,3,0),new(-8.5f,2.8f,3),new(-5,4.3f,2.2f),
            new(-1.6f,5.7f,3,2),new(2,4.6f,2),new(5,1,3,1),new(8.5f,2.6f,2),new(12,4,4)},
        // Well: two spiral staircases merge at the crown.
        new Island[]{new(-5,1,3,0),new(-8,2.6f,2),new(-5,4.2f,2.4f),new(-2,5.8f,2),
            new(5,1,3,1),new(8,2.6f,2),new(5,4.2f,2.4f),new(2,5.8f,2),
            new(0,7.4f,3,2),new(3.7f,8.9f,2.8f),new(7.4f,10.3f,4)},
        // Moving rift: two altitudes, then a chain of isolated rifts.
        new Island[]{new(-5,1.5f,2.6f),new(-9,2.5f,3,0),new(-5,4,2.6f),new(-1.5f,5.6f,2,2),
            new(5,1,3,1),new(9,1.6f,2),new(12.4f,3,2),new(16,1.6f,2.2f),new(20,.5f,4)},
        // Sanctuary: four radial chambers with a high central shortcut.
        new Island[]{new(-5,1,3,0),new(-8.6f,2.6f,2.5f),new(-5,4.2f,3,2),new(-1.7f,5.7f,2),
            new(1.7f,5.7f,2),new(5,4.2f,3,3),new(5,1,3,1),new(8.6f,2.6f,2.5f),
            new(12,1.3f,2),new(16,0,5)},
        // Abyss: wide duelling floor with two elevated seals.
        new Island[]{new(-5,1.4f,3,0),new(-8,2.8f,2),new(5,1.4f,3,1),new(11.4f,0,10)}
    };
    public static IReadOnlyList<Island> Layout(int level) => atlas[level-1];
    readonly List<Vector2> anchors=new();
    readonly SpriteRenderer[] glows=new SpriteRenderer[4];
    float finishHeight;
    void PlaceMap()
    {
        anchors.Clear();
        Rock(0,0,5.8f);
        exit=16; finishHeight=0;
        if(s.bonus>0) {
            for(int j=1;j<=4;j++) Rock(4*j,j%2,2.6f);
        } else {
            foreach(var a in Layout(s.levelId)) {
                Rock(a.x,a.y,a.w);
                exit=a.x; finishHeight=a.y;
                if(a.node<0) continue;
                int j=a.node;
                targets[j]=new Vector2(a.x,a.y+1.12f);
                glows[j]=Shape("Resplandor",targets[j],2,2,"FF8A35",1);
                glows[j].sprite=halo;
                nodes[j]=Shape("Nodo",targets[j],.42f,.42f,"FFFFFF",3);
                nodes[j].sprite=crystal;
            }
            Decorate("Altar",Vector2.zero,3.5f,shrine,-1);
            if(s.arches && s.levelId>=3) Decorate("Arco",targets[1]-Vector2.up*1.12f,2.6f,shrine,-1);
            if(s.levelId==4 || s.levelId==7) Shape("Bonus",targets[0],2.4f,2.4f,"FF74BA").sprite=arch;
            if(s.levelId>=4) {
                mist=Shape("Bruma",new Vector2(exit-1.8f,finishHeight+1),1.6f,3,"FF4972",2);
                mist.sprite=halo;
            }
        }
        gate=Shape("Salida",new Vector2(exit,finishHeight+1.5f),3,3,"724183");
        gate.sprite=arch;
        Decorate("Santuario",new Vector2(exit,finishHeight),3.8f,shrine,-1);
    }
    bool At(Vector2 target) => Vector2.Distance(s.position[0],target)<1.75f && Vector2.Distance(s.position[1],target)<1.75f;
    void PulseNodes()
    {
        if(s.bonus>0) return;
        for(int j=0;j<Count(Rules.Mask(s.levelId));j++) {
            var n=nodes[j];
            n.enabled=glows[j].enabled=(s.nodes&(1<<j))==0;
            n.transform.position=targets[j]+Vector2.up*(.14f*Mathf.Sin(2.4f*s.time+j));
            n.transform.rotation=Quaternion.Euler(0,0,45+8*Mathf.Sin(s.time*2));
        }
    }
}
