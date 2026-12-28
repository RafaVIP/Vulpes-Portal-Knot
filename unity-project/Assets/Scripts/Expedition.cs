using UnityEngine;

public partial class KnotGame
{
    bool chart;
    Transform destination;
    void Travel()
    {
        if(!destination) return;
        var point=(Vector2)destination.position+Vector2.up;
        destination=null;
        var body=bodies[0];
        body.transform.position=point;
        body.position=s.position[0]=point;
        body.linearVelocity=s.velocity[0]=Vector2.zero;
        dash[0]=jump[0]=0;
        transform.position=new Vector3(point.x,point.y+1,-10);
        Tone(1.5f);
    }
    SpriteRenderer[] relics;
    void ToggleChart()
    {
        if(chart) suppressPortalClick=true;
        chart=!chart; mapIndex=0;
        TogglePause();
    }
    public static int HeartCount(int enemies) => enemies/10;
    int HeartAnchor(int i) => (i+1)*(surfaces.Count-1)/(relics.Length+1);
    void PlantShards()
    {
        relics=new SpriteRenderer[s.bonus>0?0:HeartCount(RoomEnemyCount(s))];
        if(s.bonus<=0) s.shards&=(1<<relics.Length)-1;
        for(int i=0;i<relics.Length;i++) {
            var jewel=relics[i]=Shape("Corazón",anchors[HeartAnchor(i)],.79f,.79f,"FFFFFF",4);
            jewel.sprite=heart;
        }
    }
    void DrawShards()
    {
        for(int i=0;i<relics.Length;i++) {
            var jewel=relics[i];
            jewel.enabled=(s.shards&(1<<i))==0;
            jewel.transform.position=HeartPosition(i);
        }
    }
    Vector2 HeartPosition(int index) =>
        anchors[HeartAnchor(index)]+Vector2.up*(.25f+.1f*Mathf.Sin(3*s.weatherTime+index));
    void CollectShards()
    {
        for(int i=0;i<relics.Length;i++) {
            if((s.shards&(1<<i))!=0) continue;
            for(int j=0;j<party;j++) {
                if(Vector2.Distance(bodies[j].position,HeartPosition(i))>.92f) continue;
                if(!s.CollectHeart(i,Hero(j))) continue;
                Tone(2);
                break;
            }
        }
    }
    void DiagonalRoute(Vector2 a,Vector2 b)
    {
        var old=GUI.matrix;
        RotateHud(Bearing(b-a),a);
        Box(new Rect(a.x,a.y-1,Vector2.Distance(a,b),2),"BE86FF",.87f);
        GUI.matrix=old;
    }
    void ChartPortal(Vector2 p,float size){
        Box(new Rect(p.x-size*.4f,p.y-size,size*.8f,size),"E2BAFF",1,size*.4f);
        Box(new Rect(p.x-size*.4f+1,p.y-size+1,size*.8f-2,size-2),"271438",1,size*.35f);
        Stamp(whirl,p.x,p.y-size*.5f,size*.51f,size*.7f);
    }
    void DrawChart()
    {
        float cx=uiWidth/2,cy=uiHeight/2;
        Box(new Rect(0,0,uiWidth,uiHeight),"0B081A",.76f);
        Box(new Rect(34,36,uiWidth-68,uiHeight-72),"18132E",.98f,18);
        TextAt(new Rect(62,53,uiWidth-240,36),titles[s.levelId-1],24,Cream,false,true);
        if(Button(new Rect(uiWidth-169,55,110,33),usingPad?"Vista  Cerrar":"M   Cerrar")) { ToggleChart(); return; }
        int alive=0;
        if(s.bonus<=0) foreach(var f in s.foes) if(f.hp>0) alive++;
        if(s.arena) TextAt(new Rect(62,93,300,24),Full?"ACTIVA LA SALIDA":Cathedral?"DERROTA A MESSIFER":Grove?"VENCE A MADREMONTE":"DERROTA AL MÉDICO",13,Gold);
        else TextAt(new Rect(62,93,210,24),"NODOS   "+Count(s.nodes)+" / "+Count(Rules.Mask(s.levelId)),13,Gold);
        if(!s.arena) TextAt(new Rect(222,93,210,24),"CORAZONES   "+Count(s.shards)+" / "+relics.Length,13,"FF91AC");
        TextAt(new Rect(405,93,210,24),"ENEMIGOS   "+alive,13,"FF7796");
        TextAt(new Rect(575,93,210,24),"SANTUARIO",13,"99F590");
        var min=s.arena?Vector2.left*BridgeWidth/2:Vector2.zero; var max=-min;
        foreach(var floor in surfaces) {
            min=Vector2.Min(min,floor.origin);
            max=Vector2.Max(max,floor.origin);
        }
        float scale=Mathf.Min((uiWidth-198)/(max.x-min.x),(uiHeight-290)/Mathf.Max(1,max.y-min.y));
        if(plan!=null){
            min=plan.Local(0,0); max=plan.Local(plan.w,plan.h);
            scale=Mathf.Min((uiWidth-124)/plan.w,(uiHeight-235)/plan.h);
        }
        Vector2 Plot(Vector2 p) => new Vector2(cx,cy+10)+Vector2.Scale(p-(min+max)*.5f,new Vector2(scale,-scale));
        if(plan!=null) {
            var corner=Plot(new Vector2(min.x,max.y));
            var frame=new Rect(corner.x,corner.y,plan.w*scale,plan.h*scale);
            Box(new Rect(frame.x-2,frame.y-2,frame.width+4,frame.height+4),Gold,.68f,3);
            GUI.DrawTexture(frame,survey);
            Box(frame,"08081D",.37f);
            foreach(float x in new[]{frame.xMin,frame.xMax})
                foreach(float y in new[]{frame.yMin,frame.yMax}) Jewel(x,y,8,Gold);
            foreach(var t in plan.spikes){
                var q=Plot(plan.Local(t.x,t.y));
                Jewel(q.x,q.y-3,6,"FF863E");
            }
            foreach(var lift in plan.lifts) {
                Vector2 a=Plot(plan.Local(lift.x,lift.end)),b=Plot(plan.Local(lift.x,lift.y));
                Box(new Rect(a.x-1,a.y,2,b.y-a.y),"FFD07D",.62f);
            }
            for(int j=0;j<plan.gates.Length;j++){
                var g=plan.gates[j];
                if(Broken(j)) continue;
                Vector2 a=Plot(plan.Local(g.x+g.dx,g.y+g.h)),b=Plot(plan.Local(g.x,g.y));
                if(g.dx!=0) DiagonalRoute(a,b);
                else Box(new Rect(a.x-1.5f,a.y,3,b.y-a.y),g.kind=="G"?"67F392":g.kind=="D"?"5EDFFF":"BF87FF",.86f);
                if(g.kind=="F"){ChartPortal(a,10);ChartPortal(b,10);}
            }
        }
        foreach(var floor in surfaces) {
            var p=Plot(floor.root.position);
            float w=floor.width*scale;
            if(FreeExplore && usingPad && floor==surfaces[mapIndex]) Jewel(p.x,p.y-8,12,"6DFEFF");
            float rise=floor.kind=="r"?5*scale:0;
            var mouse=Event.current.mousePosition;
            float surfaceY=p.y+(mouse.x-p.x)*rise/w;
            bool hover=FreeExplore && floor.solid.enabled &&
                new Rect(p.x-w/2,surfaceY-5,w,12).Contains(mouse);
            var matrix=GUI.matrix;
            if(rise>0) {
                GUI.matrix=AroundHudPoint(matrix,p,Mathf.Atan2(rise,w)*Mathf.Rad2Deg);
                w=Mathf.Sqrt(w*w+rise*rise);
            }
            string edge=floor.kind is "m" or "lift" or "j"?"FFC470":floor.kind=="e"?"7BCBFF":"DCD4F4";
            Box(new Rect(p.x-w/2-1,p.y-1,w+2,5),InkBlue,.95f,2);
            Box(new Rect(p.x-w/2,p.y,w,3),!floor.solid.enabled?"605574":hover?"59FFDA":edge,1,1);
            GUI.matrix=matrix;
            if(hover) Jewel(p.x,p.y-8,7,"59FFDA");
            if(hover && Event.current.type==EventType.MouseDown) {
                destination=floor.root;
                Event.current.Use(); ToggleChart(); return;
            }
        }
        void Mark(Vector2 point,string color,int size,float lift=0) {
            var p=Plot(point);
            Jewel(p.x,p.y-lift,size+3,InkBlue);
            Jewel(p.x,p.y-lift,size,color);
        }
        if(s.bonus<=0) {
            for(int i=0;i<relics.Length;i++) if(relics[i].enabled) {
                var p=Plot(HeartPosition(i));
                Stamp(heart,p.x,p.y,14,14);
            }
            foreach(var f in s.foes) if(f.hp>0) Mark(f.pos,"FF7796",6,3);
            for(int j=0;j<Count(Rules.Mask(s.levelId));j++)
                if((s.nodes&(1<<j))==0){
                    var gem=Plot(targets[j]);
                    Mark(targets[j],Gold,13,5);
                    Jewel(gem.x,gem.y-5,6,"FFF7C8");
                }
        }
        Mark(new Vector2(exit,finishHeight),Full?"99F590":"97899C",13,8);
        for(int j=0;j<party;j++){
            var pin=Plot(s.position[j]);
            string tint=j==0?"FFFFFF":"C677FF";
            Jewel(pin.x,pin.y,9,tint);
            Box(new Rect(pin.x-11,pin.y-22,22,22),tint,1,11);
            Box(new Rect(pin.x-9,pin.y-20,18,18),InkBlue,1,9);
            TextAt(new Rect(pin.x-10,pin.y-21,20,20),(j+1).ToString(),12,tint,true);
        }
        TextAt(new Rect(55,uiHeight-104,uiWidth-110,45),FreeExplore && usingPad?"Stick   Elegir isla     /     A   Viajar     /     Vista   Cerrar":FreeExplore?"Selecciona una plataforma para viajar   ·   V para volar":
            online?"La partida en línea sigue activa":"P1 blanco    ·    P2 violeta    ·    Cada corazón recupera una vida",14,Cream,true);
    }
}
