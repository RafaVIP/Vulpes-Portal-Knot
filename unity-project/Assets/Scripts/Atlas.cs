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
        // Relay: a low runway, then a second lane above it leading back west.
        new Island[]{new(5.5f,.3f,4),new(11,.5f,5,1),new(15.4f,1.9f,2.6f),
            new(12,3.4f,3),new(6.8f,4,5),new(1.5f,4.3f,3.6f,0),new(-3.8f,4,4.5f)},
        // Quarry: climb a narrow zigzag chimney using piston launches.
        new Island[]{new(3.8f,1.3f,2),new(.6f,2.8f,2.5f),new(-3,4.2f,3,0),
            new(.4f,5.7f,2.2f),new(3.8f,7.1f,3,1),new(.5f,8.6f,2.3f),new(-3.3f,10,4)},
        // Pendulum: two branches split at the plaza; moving steps reunite at the gallery.
        new Island[]{new(-5.3f,.2f,3.8f,0),new(-9.4f,1.7f,2.7f),new(-6,3.2f,2.6f),new(-2,4.7f,3,2),
            new(4.7f,1.25f,2.5f),new(8.7f,2.5f,3.3f,1),new(12.3f,1.4f,2.6f),new(16,.15f,4.3f)},
        // Frost: a long downhill slalom with ice shelves and a ravine at the end.
        new Island[]{new(6,-1,5,0),new(12,-2.5f,5),new(18,-4,4),new(23,-4.8f,3.2f,1),
            new(28,-6.4f,4),new(33,-5.4f,4.4f),new(38,-6.8f,4.8f)},
        // Mirror: a broken path to the west with staggered light bridges.
        new Island[]{new(-4.9f,1.5f,2.5f),new(-8.6f,2.8f,3,0),new(-12,1.4f,2.6f),
            new(-16,0,3.2f,1),new(-20,1.3f,2.6f),new(-24,2.6f,3,2),new(-28,3.9f,4)},
        // Well: pogo pads ascend either wall, with a shared exit at the top.
        new Island[]{new(-4,1.4f,2.4f,0),new(-6.8f,3,2),new(-3.9f,4.6f,2.4f),
            new(4,1.4f,2.4f,1),new(6.8f,3,2),new(3.9f,4.6f,2.4f),new(0,6.1f,2.6f,2),
            new(-3,7.7f,2),new(.2f,9.3f,2.2f),new(3.6f,10.9f,3.6f)},
        // Fracture: a suspended rail crossing with long lateral transfers.
        new Island[]{new(5,1.1f,2.6f),new(9.1f,2.3f,3,0),new(13,1.1f,2.4f),new(17,0,3,1),
            new(21,1.2f,2.5f),new(25,2.6f,3,2),new(29,3.5f,2.6f),new(33,4.3f,4)},
        // Thread: an elevated figure eight with four seals in opposing wind currents.
        new Island[]{new(-4.6f,1.2f,3,0),new(-8.3f,2.8f,2.5f),new(-6.1f,4.4f,2),
            new(-3.1f,6,3,2),new(0,4.6f,2),new(3.1f,6,3,3),new(6.1f,4.4f,2),
            new(8.3f,2.8f,2.5f),new(4.6f,1.2f,3,1),new(0,7.5f,2.4f),new(0,9,4)},
        // Abyss: open boss arena with an overhead vortex.
        new Island[]{new(-5.5f,1.4f,3,0),new(-8.5f,2.8f,2),new(5,1.4f,3,1),new(11.4f,0,10)}
    };
    public static IReadOnlyList<Island> Layout(int level) => atlas[level-1];
    readonly List<Vector2> anchors=new();
    readonly SpriteRenderer[] glows=new SpriteRenderer[4];
    float finishHeight;
    void PlaceMap()
    {
        anchors.Clear(); surfaces.Clear();
        Rock(0,0,5.8f);
        exit=16; finishHeight=0;
        if(s.bonus>0) {
            if(s.levelId==7) {
                for(int j=1;j<=6;j++) Rock(j*3,j*1.35f,2.35f);
                exit=18; finishHeight=8.1f;
            } else for(int j=1;j<=4;j++) Rock(4*j,j%2,2.6f);
        } else {
            var route=Layout(s.levelId);
            for(int step=0;step<route.Count;step++) {
                var a=route[step];
                Rock(a.x,a.y,a.w,a.node<0 && step<route.Count-1);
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
            if(s.levelId==4 || s.levelId==8 || s.levelId==9) {
                mist=Shape("Bruma",new Vector2(exit-1.8f,finishHeight+1),1.6f,3,"FF4972",2);
                mist.sprite=halo;
            }
        }
        gate=Shape("Salida",new Vector2(exit,finishHeight+1.5f),3,3,"724183");
        gate.sprite=arch;
        Decorate("Santuario",new Vector2(exit,finishHeight),3.8f,shrine,-1);
    }
    bool At(Vector2 target) => Vector2.Distance(s.position[0],target)<1.75f && (solo || Vector2.Distance(s.position[1],target)<1.75f);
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
