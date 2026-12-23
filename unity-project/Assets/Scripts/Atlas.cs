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
        // El jardín bifurcado
        new Island[]{
            new(-5f,1f,4f),new(-9f,1f,4f),new(-13f,1f,4f),new(-17f,1f,4f),new(-20,3,4),
            new(-16,5,4,0),new(-12,6,4.34f),new(-8,5,3.89f),new(-4,4,4.54f),new(5f,1.5f,4f),
            new(9f,1.5f,4f),new(13f,1.5f,4f),new(17f,1.5f,4f),new(21f,1.5f,4f),new(26,1,4.34f),
            new(30,2,3.89f),new(34,3.5f,4),new(38,4,4.09f),new(43,3,4,1),new(13,0,3.89f),
            new(17,-1,4.54f),new(22,-1,4.09f),new(26,4,4),new(29,5.5f,3.89f),new(33,7,4.54f),
            new(37,6,4.09f),new(48,2,5)},
        // Acueducto de regreso
        new Island[]{
            new(5f,0f,4.83333f),new(9.83333f,0f,4.83333f),new(14.6667f,0f,4.83333f),new(19.5f,0f,4.83333f),new(24.3333f,0f,4.83333f),
            new(29.1667f,0f,4.83333f),new(34f,0f,4.83333f),new(39,1,3.73f),new(43,2.5f,4.38f),new(40,4,3.93f),
            new(36,5.5f,4,0),new(32,6,3.73f),new(28f,6f,4.4f),new(23.6f,6f,4.4f),new(19.2f,6f,4.4f),
            new(14.8f,6f,4.4f),new(10.4f,6f,4.4f),new(6f,6f,4.4f),new(2,6,4.18f),new(-2,7,3.73f),
            new(-6,8,4.38f),new(-10,7,3.93f),new(-14,8,4),new(-18,9,4,1),new(24,8,4.38f),
            new(28,9,3.93f),new(32,10,4.18f),new(36,9,3.73f),new(12,3,4),new(-4,4,3.93f),
            new(-8,5,4.18f),new(-23,10,5)},
        // Dos chimeneas y una galería
        new Island[]{
            new(4,1.4f,3),new(1,3,3),new(-2,4.5f,3),new(-5,6,3),new(-2,7.5f,3),
            new(1,9,3),new(4,10.5f,3),new(7,12,3),new(4,13.5f,3),new(1,15,3),
            new(-2,16.5f,3),new(-5,18,3,0),new(-9f,17f,3.75f),new(-12.75f,17f,3.75f),new(-16.5f,17f,3.75f),
            new(-20.25f,17f,3.75f),new(-24f,17f,3.75f),new(-21,19,3),new(-18,20.5f,3),new(-15,22,3),
            new(-12,23.5f,3),new(-15,25,3),new(-18,26.5f,3),new(-21,28,3),new(-24,29.5f,3,1),
            new(-21,31,3),new(-18,32.5f,3),new(-15,34,3),new(-9,7,3),new(-12,8.5f,3),
            new(-9,10,3),new(-5,11,3),new(-16,12,3),new(-12,13,3),new(-8,35,9)},
        // Las agujas del reloj
        new Island[]{
            new(-5f,1f,4f),new(-9f,1f,4f),new(-13f,1f,4f),new(-17f,1f,4f),new(-21,2,4,0),
            new(-24,3.5f,3.61f),new(-20,5,3.86f),new(-17,6.5f,3.41f),new(-13,8,4.06f),new(-9,9,3.61f),
            new(-5,10,4),new(-1,11,4,2),new(3,10,4.06f),new(7,9,3.61f),new(11,8,3.86f),
            new(15,7,3.41f),new(19,6,4),new(23,5,3.61f),new(5f,1f,4f),new(9f,1f,4f),
            new(13f,1f,4f),new(17f,1f,4f),new(21f,1f,4f),new(25,2,3.41f),new(29,3,4.06f),
            new(33,4,4,1),new(37,5,3.86f),new(41,4,3.41f),new(45,3,4),new(-2,3,3.61f),
            new(-5,4.5f,3.86f),new(-2,6,3.41f),new(1,7,4.06f),new(4,4,3.61f),new(-12,4,4),
            new(-8,5.5f,3.41f),new(31,7,4.06f),new(35,8,3.61f),new(39,7,3.86f),new(49,2,5)},
        // El glaciar quebrado
        new Island[]{
            new(6,-1,4.15f),new(11,-2,4.15f),new(16,-3,4.15f),new(21,-4,4.15f),new(26,-5,4),
            new(31,-6,4.15f),new(36,-7,4.15f),new(41,-8,4.15f),new(46,-9,4,0),new(51f,-11f,5f),
            new(56f,-11f,5f),new(61f,-11f,5f),new(66f,-11f,5f),new(71f,-11f,5f),new(75,-9.5f,4.15f),
            new(79,-8,4.15f),new(84,-7,4),new(89,-8,4.15f),new(94,-9,4.15f),new(99,-10,4.15f),
            new(104,-11,4.15f),new(109,-12,4.15f),new(114,-13,4,1),new(119,-14,4.15f),new(124,-15,4.15f),
            new(129,-16,4.15f),new(134,-15,4.15f),new(138,-13.5f,4.15f),new(142,-12,4),new(146,-11,4.15f),
            new(17,0,4.15f),new(21,1,4.15f),new(25,2,4.15f),new(30,1,4.15f),new(35,0,4),
            new(40,-1,4.15f),new(45,-2,4.15f),new(50,-3,4.15f),new(91f,-4f,4.25f),new(95.25f,-4f,4.25f),
            new(99.5f,-4f,4.25f),new(103.75f,-4f,4.25f),new(108f,-4f,4.25f),new(113,-6,4.15f),new(118,-7,4.15f),
            new(14,-1.5f,4.15f),new(87,-6f,4),new(151,-10,5)},
        // El espejo invertido
        new Island[]{
            new(-5,1,3.74f),new(-9,2,3.29f),new(-13,3,3.54f),new(-17,4,3.09f),new(-21,5,4),
            new(-25,6,3.29f),new(-29,7,3.54f),new(-33,8,3.09f),new(-37,9,3.74f),new(-41,10,4,0),
            new(-45,9,4),new(-49,8,3.09f),new(-53,7,3.74f),new(-57,6,3.29f),new(-61,5,3.54f),
            new(-65,4,3.09f),new(-69,3,4),new(-73,2,3.29f),new(-77,1,4,1),new(-80,2.5f,3.09f),
            new(-77,4,3.74f),new(-74,5.5f,3.29f),new(-71,7,4),new(-68,8.5f,3.09f),new(-65,10,3.74f),
            new(-62,11.5f,3.29f),new(-59,13,3.54f),new(-55,14,3.09f),new(-51f,16f,4f),new(-47f,16f,4f),
            new(-43f,16f,4f,2),new(-39f,16f,4f),new(-35,17,3.74f),new(-31,16,3.29f),new(-27,15,4),
            new(-23,14,3.09f),new(-19,13,3.74f),new(-15,12,3.29f),new(-11,11,3.54f),new(-7,10,3.09f),
            new(-17f,0f,4f),new(-21f,0f,4f),new(-25f,0f,4f),new(-29f,0f,4f),new(-33f,0f,4f),
            new(-37,3,3.29f),new(-55,4,4),new(-59,3,3.09f),new(-63,2,3.74f),new(-3,10,5)},
        // Raíces en espiral
        new Island[]{
            new(-4,1.5f,3),new(-7,3,3),new(-10,4.5f,3,0),new(-7,6,2.93f),new(-4,7.5f,3),
            new(-1,9,3),new(2,10.5f,3),new(5,12,2.93f),new(8,13.5f,3),new(11,15,3),
            new(8,16.5f,3),new(5,18,2.93f),new(2,19.5f,3),new(-1,21,3),new(-4,22.5f,3),
            new(-7,24,2.93f),new(-10,25.5f,3),new(-7,27,3),new(-4,28.5f,3),new(-1,30,2.93f),
            new(2,31.5f,3),new(5,33,3),new(8,34.5f,3),new(11,36,3,1),new(8,37.5f,3),
            new(5,39,3),new(2,40.5f,3),new(-1,42,2.93f),new(-4,43.5f,3),new(-7,45,3),
            new(-10,46.5f,3,2),new(-7,48,2.93f),new(-4,49.5f,3),new(-1,51,3),new(2,52.5f,3),
            new(5,54,2.93f),new(8,55.5f,3),new(4f,3f,8f),new(12f,3f,8f),new(20f,3f,8f),
            new(7,6,3),new(4,7.5f,3),new(1,24,3),new(4,25.5f,2.93f),new(7,27,3),
            new(4,28.5f,3),new(-4,34,3),new(-7,35.5f,2.93f),new(-4,37,3),new(0,38,3),
            new(11,57,3)},
        // Rieles sin suelo
        new Island[]{
            new(5f,1.5f,4f),new(9f,1.5f,4f),new(13f,1.5f,4f),new(17f,1.5f,4f),new(21,3,4),
            new(25,2,2.97f),new(29,1,3.22f),new(33,0,2.77f),new(37,1,3.42f),new(41,2,2.97f),
            new(45,3,4,0),new(49,4,2.77f),new(53,5,3.42f),new(57,6,2.97f),new(61,7,3.22f),
            new(65,8,2.77f),new(69,7,4,1),new(73,6,2.97f),new(77,5,3.22f),new(81,4,2.77f),
            new(85,3,3.42f),new(89,2,2.97f),new(93,1,4),new(97,0,2.77f),new(101,1,3.42f),
            new(105,2,2.97f),new(109,3,3.22f),new(113,4,2.77f),new(117,5,4),new(121,6,4,2),
            new(125,7,3.22f),new(129,8,2.77f),new(133,9,3.42f),new(137,10,2.97f),new(141,11,4),
            new(18,5,2.77f),new(22,6,3.42f),new(26,7,2.97f),new(30,8,3.22f),new(34,7,2.77f),
            new(38,6,4),new(42,7,2.97f),new(55f,1f,4f),new(59f,1f,4f),new(63f,1f,4f),
            new(67f,1f,4f),new(71f,1f,4f),new(75f,1f,4f),new(79f,1f,4f),new(106,5,2.97f),
            new(110,6,3.22f),new(114,7,2.77f),new(118,8,4),new(122,9,2.97f),new(126,10,3.22f),
            new(15,3.5f,2.77f),new(52,3,3.42f),new(102,3.5f,2.97f),new(145,12,5)},
        // Los cuatro vientos
        new Island[]{
            new(-4,1,3.26f),new(-8,2,2.81f),new(-12,3,3.06f),new(-16,4,2.61f),new(-20,5,4),
            new(-24f,7f,4f),new(-28f,7f,4f),new(-32f,7f,4f,0),new(-28,9,3),new(-24,11,2.81f),
            new(-20,12,4),new(-16,13,2.61f),new(-12,14,3.26f),new(-8,15,2.81f),new(-4,16,3.06f),
            new(4,1,2.61f),new(8,2,4),new(12,3,2.81f),new(16,4,3.06f),new(20,5,2.61f),
            new(24f,7f,4f),new(28f,7f,4f),new(32f,7f,4f,1),new(28,9,3),new(24,11,3.26f),
            new(20,12,2.81f),new(16,13,3.06f),new(12,14,2.61f),new(8,15,4),new(4,16,2.81f),
            new(0,17,3.06f),new(-3,18.5f,2.61f),new(-6,20,3.26f),new(-9,21.5f,2.81f),new(-12,23,4),
            new(-15,24.5f,4,2),new(-12,26,3.26f),new(-9,27.5f,2.81f),new(-6,29,3.06f),new(-3,30.5f,2.61f),
            new(0,32,4),new(3,30.5f,2.81f),new(6,29,3.06f),new(9,27.5f,2.61f),new(12,26,3.26f),
            new(15,24.5f,4,3),new(12,23,4),new(9,21.5f,2.61f),new(6,20,3.26f),new(3,18.5f,2.81f),
            new(-3,4,3.06f),new(-6,5.5f,2.61f),new(-3,7,4),new(0,8.5f,2.81f),new(3,10,3.06f),
            new(6,11.5f,2.61f),new(3,13,3.26f),new(0,14.5f,2.81f),new(-3,33.5f,4),new(0,35,5)},
        // La procesión del eclipse
        new Island[]{
            new(-5,1,3.1f),new(-9,2,2.65f),new(-13,3,2.9f),new(-17,4,2.45f),new(-21,5,4),
            new(-25,6,2.65f),new(-29,7,2.9f),new(-33,8,4,0),new(-29,9.5f,3.1f),new(-25,11,2.65f),
            new(-21,12,4),new(-17,13,2.45f),new(-13,14,3.1f),new(-9,15,2.65f),new(-5,16,2.9f),
            new(-1,17,2.45f),new(3,16,4),new(7,15,2.65f),new(11,14,2.9f),new(15,13,2.45f),
            new(19,12,3.1f),new(23,11,2.65f),new(27,10,4),new(31,9,2.45f),new(35,8,3.1f),
            new(39,7,2.65f),new(43,6,2.9f),new(47,5,2.45f),new(51,4,4,1),new(55,3,2.65f),
            new(59f,0f,4f),new(63f,0f,4f),new(67f,0f,4f),new(71f,0f,4f),new(75f,0f,4f),
            new(79f,0f,4f),new(5,1,3.1f),new(9,2,2.65f),new(13,3,2.9f),new(17,4,2.45f),
            new(21,5,4),new(25,6,2.65f),new(29,7,2.9f),new(-2,4,2.45f),new(-5,5.5f,3.1f),
            new(-8,7,2.65f),new(-11,8.5f,4),new(-14,10,2.45f),new(47f,0f,4f),new(51f,0f,4f),
            new(55f,0f,4f),new(59f,1.8f,3f),new(68,1.5f,4),new(71,3,2.65f),new(75,4.5f,2.9f),
            new(79,3,2.45f),new(82,1.5f,3.1f),new(86,0,12)}
    };
    public static IReadOnlyList<Island> Layout(int level) => atlas[level-1];
    readonly List<Vector2> anchors=new();
    readonly SpriteRenderer[] glows=new SpriteRenderer[4];
    float finishHeight;
    void PlaceMap()
    {
        traps.Clear(); anchors.Clear(); surfaces.Clear();
        if(s.arena) { PlaceArena(); return; }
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
                Rock(a.x,a.y,a.w,!Promenade(step+1) && a.node<0 && step%6!=4 && step<route.Count-1);
                exit=a.x; finishHeight=a.y;
                if(a.node<0) continue;
                int j=a.node;
                targets[j]=new Vector2(a.x,a.y+1.12f);
                glows[j]=Shape("Resplandor",targets[j],2,2,"FF8A35",1);
                glows[j].sprite=halo;
                nodes[j]=Shape("Nodo",targets[j],.42f,.42f,"FFFFFF",3);
                nodes[j].sprite=crystal;
            }
            DressWalks();
            Decorate("Altar",Vector2.zero,3.5f,shrine,-1);
            var origin=Shape("Puerta de origen",Vector2.up*1.35f,2.6f,2.65f,"FFFFFF",-2);
            origin.sprite=arch; Vortex(origin);
            if(s.arches && s.levelId>=3) for(int j=0;j<Count(Rules.Mask(s.levelId));j++)
                Decorate("Arco",targets[j]-Vector2.up*1.12f,2.6f,shrine,-1);
            if(s.levelId==4 || s.levelId==7) {
                var bonusGate=Shape("Bonus",targets[0],2.4f,2.4f,"FF74BA");
                bonusGate.sprite=arch; Vortex(bonusGate);
            }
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
        if(s.bonus>0 || s.arena) return;
        for(int j=0;j<Count(Rules.Mask(s.levelId));j++) {
            var n=nodes[j];
            n.enabled=glows[j].enabled=(s.nodes&(1<<j))==0;
            n.transform.position=targets[j]+Vector2.up*(.14f*Mathf.Sin(2.4f*s.weatherTime+j));
            n.transform.rotation=Quaternion.Euler(0,0,45+8*Mathf.Sin(s.weatherTime*2));
        }
    }
}
