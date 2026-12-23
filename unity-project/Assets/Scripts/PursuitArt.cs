using UnityEngine;
using static LastPursuit;

public partial class KnotGame
{
    Sprite inferno;
    void PrepareFlames() {
        if(!inferno) inferno=Effect(128,384,(x,y)=>{
            // Periodic tongues wrap seamlessly as the two layers rise at different speeds.
            float a=y*Mathf.PI/192;
            float edge=63+11*Mathf.Sin(6*a)+7*Mathf.Sin(14*a+2)+4*Mathf.Cos(29*a);
            float u=x/edge;
            float curl=Mathf.Sin(11*a+6*u+2*Mathf.Cos(9*a-5*u));
            float heat=1-u+.16f*curl+.06f*Mathf.Sin(31*a+8*u);
            var color=Color.Lerp(new Color(1,.04f,.28f),new Color(1,.48f,.12f),heat*2);
            color=Color.Lerp(color,new Color(1,.93f,.84f),heat*2- .66f);
            color.a=Mathf.Clamp01(heat*6+.9f);
            return color;
        });
    }
    void Firewall(float t) {
        PrepareFlames();
        Box(new Rect(0,0,65,560),"9E133F");
        for(int layer=0;layer<2;layer++) {
            float step=layer==0?560:350;
            float offset=Mathf.Repeat(t*(layer==0?132:214),step);
            GUI.color=layer==0?Ink("FF5387"):Color.white;
            for(float y=-offset;y<560;y+=step) Stamp(inferno,layer==0?80:61,y+step*.5f,layer==0?160:122,step+1);
        }
        GUI.color=Color.white;
        for(int k=0;k<20;k++){
            float y=Mathf.Repeat(k*83-t*158,560),x=81+29*Mathf.Cos(k+t*4);
            Ember(x,y,64,"FF3064");Jewel(x,y,k%5+2,Cream);
        }
    }
    void Ember(float x,float y,float size,string tint) {
        GUI.color=Ink(tint); Stamp(halo,x,y,size,size);GUI.color=Color.white;
    }
    void HellGate(float x,float y,float h,float time) {
        Ember(x,y,h*1.6f,"FF1661");
        Box(new Rect(x-h*.24f,y-h*.46f,h*.48f,h*.92f),"200C2C",1,h*.24f);
        GUI.color=Ink("FF88BA");Stamp(arch,x,y,h*.73f,h);GUI.color=Color.white;
        for(int i=0;i<20;i++){
            float a=time*4+i*.31416f;
            Jewel(x+h*.235f*Mathf.Cos(a),y+h*.43f*Mathf.Sin(a),h*(.014f+i*.001f),i%3==0?Cream:"FF457F");
        }
    }
    void Colossus(float x,float y,float t) {
        float lift=10*Mathf.Sin(t*2.7f);
        Ember(x,y,650,"B70F48");
        Stamp(rigArt[1,0],x,y+lift,468,675,5);
        Stamp(rigArt[1,3],x-37,y-84+lift,214,179,7+lift);
        Stamp(rigArt[1,1],x-83,y-68+lift,102,209,19);
        Stamp(rigArt[1,2],x-140,y+68+lift,97,227,18+lift*.6f);
        Ember(x-187,y+140+lift,148,"FF3366");
        Stamp(fireball[(int)(t*11)%4],x-187,y+140+lift,82,82,-90);
    }
    void Abduction(float t) {
        float grab=Mathf.SmoothStep(0,1,(t-1.1f)/1.3f),pull=Mathf.SmoothStep(0,1,(t-2.65f)/1.45f);
        float y=-240+354*grab-125*pull;
        Colossus(783,320,t);
        Stamp(rigArt[1,2],516,y,211,493,-5+6*Mathf.Sin(t));
        float size=192*Mathf.SmoothStep(0,1,(t-1.85f)/.82f);
        if(size>1) HellGate(462,y+174,size,t);
        for(int i=0;i<party;i++){
            float x=Mathf.Lerp(400-i*90,462,pull),py=Mathf.Lerp(436,y+174,pull);
            Ember(x,py,146,"FF9254");
            Stamp(poses[Hero(i),6],x,py,92*(1-pull),92*(1-pull),pull*480);
        }
        Box(new Rect(0,470,960,90),"10091F",.91f);
        TextAt(new Rect(0,473,960,28),"M E S I F E R",14,Rose,true);
        TextAt(new Rect(0,500,960,38),"¿Pensaste que me habías derrotado?",25,Cream,true,true);
        Box(new Rect(0,0,960,560),"090419",Mathf.Clamp01((t-4.1f)*1.5f));
    }
    void ChaseView() {
        var c=s.chase;
        var prev=GUI.matrix;
        float scale=Mathf.Min(uiWidth/960,uiHeight/560);
        Box(new Rect(0,0,uiWidth,uiHeight),"090419");
        GUI.matrix=prev*Matrix4x4.TRS(new Vector3((uiWidth-960*scale)/2,(uiHeight-560*scale)/2,0),Quaternion.identity,Vector3.one*scale);
        GUI.BeginGroup(new Rect(0,0,960,560));
        float t=c.clock, left=c.fire-65;
        float scroll=Mathf.Repeat(left*.23f,960);
        bool mirror=(Mathf.FloorToInt(left*.23f/960)&1)!=0;
        for(int n=0;n<=1;n++) Stamp(cathedralSky,480-scroll+n*960,280,961,560,0,(n==1)!=mirror);
        int wing=Wing(c.team[0].x);
        Box(new Rect(0,0,960,560),wing==0?"110C27":wing==1?"0A244F":"580B1A",.42f);
        for(int k=0;k<56;k++){
            float x=Mathf.Repeat(k*137-left*.49f-t*27,960);
            Jewel(x,560-Mathf.Repeat(t*(52+k%13)+k*113,560),2+k%4,"FF8650");
        }
        if(c.stage==Intro) Abduction(c.age);
        else ChaseRoad(c,t,left);
        GUI.EndGroup();GUI.matrix=prev;
    }
    void ChaseRoad(LastPursuit c,float t,float left) {
        const float floor=444;
        float end=Altar-left;
        if(end<1220) {
            Colossus(end+152,304,t);
            for(int j=0;j<Bolts.Length;j++) {
                float phase=Drop(j,t),x=Bolts[j]-left;
                Box(new Rect(x-35,0,70,floor),"FF2354",.09f+phase*.09f);
                Jewel(x,floor-12,18+6*Mathf.Sin(t*16),"FF4167");
                if(phase>.98f) {
                    float y=floor-BoltHeight(phase);
                    Ember(x,y,144,"FF3151");
                    Stamp(fireball[(int)(t*14)%4],x,y,83,83,90);
                }
            }
        }
        for(int j=Mathf.FloorToInt(left/10);j<=(left+970)/10;j++){
            float x=j*10-left;
            if(!c.Floor(j*10+5)) continue;
            Box(new Rect(x,floor,10.5f,120),"1F142D");
            Box(new Rect(x,floor,10.5f,4),"FFB880");
            if(j%5==0) {
                Box(new Rect(x+3,floor+5,4,38),"59334B");
                Jewel(x+5,floor+17,12,"A65363");
                Jewel(x+5,floor+17,5,Gold);
            }
            Box(new Rect(x,floor+36,10.5f,2),"92506B");
        }
        foreach(int entry in Thresholds) {
            float x=entry-left;
            if(x< -300 || x>1050) continue;
            for(int k=0;k<2;k++) {
                float at=x+k*190;
                Ember(at,354,242,"FFBC48");
                Stamp(arch,at,354,126,198);
                for(int j=0;j<22;j++) {
                    float a=t*2+j*Mathf.PI/11;
                    Jewel(at+41*Mathf.Cos(a),354+85*Mathf.Sin(a),7,Gold);
                }
            }
        }
        for(int j=0;j<Pits.Length;j++){
            float start=Pits[j]-left;
            if(start< -850 || start>990) continue;
            for(int k=0;k<Heights[j].Length;k++){
                int id=j*5+k;
                float x=Landing(j,k)-left;
                float dt=c.fall[id]==0?0:Mathf.Max(0,t-c.fall[id]-.86f);
                float y=floor-Heights[j][k]+850*dt*dt;
                if(y>580) continue;
                if(c.fall[id]>0) x+=Mathf.Sin(t*53)*3;
                string trim=c.fall[id]>0?"FF354A":Fragile(j,k)?"F2A257":"FBEAC5";
                Box(new Rect(x-75,y,150,28),"311D37",1,6);
                Box(new Rect(x-75,y,150,5),trim,1,2);
                for(int n=-2;n<=2;n++) Jewel(x+30*n,y+16,9,trim);
                if(Fragile(j,k)) {
                    for(int n=-1;n<=1;n++) Jewel(x+n*32,y+27,11,"E76D4B");
                } else {
                    Box(new Rect(x-43,y+28,86,350),"190E22",.87f);
                    for(int side=-1;side<=1;side+=2) Box(new Rect(x+side*38,y+27,3,350),"BD824F",.7f);
                }
            }
        }
        foreach(int wheel in Saws) {
            float x=wheel-left,y=floor-23-11*Mathf.Sin(t*5+wheel);
            if(x< -50 || x>1030) continue;
            Ember(x,y,148,"FF3446");
            for(int k=0;k<12;k++){
                float a=t*6+k*Mathf.PI/6;
                Jewel(x+28*Mathf.Cos(a),y+28*Mathf.Sin(a),15,"FFDFB0");
            }
            Box(new Rect(x-25,y-25,50,50),"831736",1,25);
            Jewel(x,y,22,Cream);
        }
        foreach(int spike in LastPursuit.Spikes)
            if(spike-left>0 && spike-left<1010)
                for(int k=-1;k<=1;k++) {
                    float x=spike-left+k*19;
                    Jewel(x,floor-11,22,"FF395D");Jewel(x,floor-19,12,Cream);
                }
        for(int j=0;j<Foes.Length;j++){
            float x=c.Monster(j)-left;
            if(x<0 || x>1040 || (c.slain&(1<<j))!=0) continue;
            bool warning=c.alert[j]>0 && c.alert[j]<.36f;
            bool right=c.facingRight[j];
            if(warning) {
                Ember(x,floor-40,140,"FF1733");
                TextAt(new Rect(x-16,floor-112,32,42),"!",26,Gold,true);
            }
            Stamp(enemies[j%2,warning?1:c.alert[j]>.36f?2+(int)(t*10)%2:(int)(t*7)%4],x,floor-29+4*Mathf.Sin(j+7*t),79,79,warning?-10:0,!right);
        }
        for(int j=0;j<Gates.Length;j++){
            float x=Gates[j]-left;
            if(x< -470 || x>1010 || (c.broken&(1<<j))!=0) continue;
            int h=Keys[j];
            string tint=WeaveColor(h);
            if(h==0) {
                for(int k=0;k<2;k++) {
                    float lip=x+(k==0?-16:Rift+16);
                    Ember(lip,floor-12,142,tint);
                    Box(new Rect(lip-17,floor-5,34,8),tint);
                    for(int n=0;n<8;n++) Jewel(lip+9*Mathf.Sin(n+t*3),floor-Mathf.Repeat(t*69+n*12,96),6,tint);
                }
                for(int k=0;k<12;k++) Jewel(x+Mathf.Repeat(t*145+k*35,Rift),floor-55+7*Mathf.Sin(t*6+k),6,tint);
            } else if(Flame(j)) {
                PrepareFlames();
                Box(new Rect(x,0,Tunnel,floor-34),"FF3E61",.2f);
                for(int k=0;k<4;k++) {
                    float at=x+16+k*32;
                    float reach=floor-77+14*Mathf.Sin(t*12+k*4);
                    Box(new Rect(at-16,0,32,reach),"D42653",.86f);
                    Box(new Rect(at-10,0,20,reach),"FF982F",.81f);
                    Stamp(inferno,at,reach,112,33,90);
                }
                Box(new Rect(x-12,floor-4,Tunnel+24,4),tint);
                for(int k=0;k<9;k++)
                    Jewel(x+Mathf.Repeat(t*168+k*15,Tunnel),floor-16,7,tint);
                for(int side=0;side<2;side++) {
                    float edge=x+side*Tunnel;
                    Ember(edge,floor-32,86,tint);
                    Box(new Rect(edge-4,0,8,floor-34),tint);
                }
            } else {
                float width=h==1?52:Tunnel, height=h==1?218:185;
                Box(new Rect(x,226,width,height),tint,1,5);
                for(int k=0;k<5;k++){
                    Box(new Rect(x+3,228+height*k/5,width-6,height/5-4),h==1?"144836":"143E5A",1,5);
                    Jewel(x+width/2,226+height*(k+.5f)/5,14,tint);
                }
            }
        }
        if(end<1050){
            if(!codex) codex=Resources.Load<Texture2D>("Book");
            for(int k=0;k<4;k++) Box(new Rect(end-64+9*k,floor-15*(k+1),128-18*k,14),"BA7C43",1,3);
            float y=floor-108+7*Mathf.Sin(t*4);
            Ember(end,y,250,"FFF077");
            GUI.DrawTexture(new Rect(end-58,y-33,116,66),codex);
        }
        for(int i=0;i<party;i++){
            var p=c.team[i];
            float x=p.x-left,y=floor-p.y-34;
            if(p.warp>0) {
                if(Wing(p.origin)==Wing(p.x)) {
                    GUI.color=Ink(WeaveColor(0));
                    Stamp(arch,p.origin-left,floor-55,82,120);
                    Stamp(arch,p.x-left,floor-55,82,120);
                    GUI.color=Color.white;
                }
                x=Mathf.Lerp(x,p.origin-left,p.warp/.29f);Ember(x,y,148,"F877FC");
            }
            if(x>910 && !solo) {
                x=903;
                TextAt(new Rect(800,99+i*32,145,30),"P"+(i+1)+"  ·  Adelante",14,Gold,true);
            }
            if(p.change>0) Ember(x,y,170,WeaveColor(p.hero));
            int frame=!p.ground?6:1+(int)(t*11)%5;
            if(p.dash>0) Stamp(slideFrames[2],x,y+12,92,60);
            else if(p.slash>0) Stamp(strikes[1,(int)(t*14)%4],x+19,y-10,132,101);
            else Stamp(poses[p.hero,frame],x,y,81,81,p.warp*1000);
            if(!solo) TextAt(new Rect(x-25,y-67,50,24),"P"+(i+1),14,Cream,true);
        }
        Firewall(t);
        ChaseGuide(c);
        if(c.stage==Burned || c.stage==Taken) {
            Box(new Rect(0,0,960,560),"120822",Mathf.Clamp01(c.age*1.7f));
            TextAt(new Rect(0,239,960,80),c.stage==Taken?"Recuperaste el Libro de los Nudos":"La página vuelve a empezar",25,Gold,true,true);
        }
    }
    void ChaseGuide(LastPursuit c) {
        float progress=Mathf.Clamp01(c.team[0].x/Altar);
        Box(new Rect(150,16,660,53),"10091E",.91f,18);
        TextAt(new Rect(156,18,648,29),"III     /     LA ÚLTIMA PÁGINA                                      "+Mathf.FloorToInt(progress*100)+" %",15,Gold,true,true);
        Box(new Rect(182,51,596,4),"52324C");
        Box(new Rect(182,51,596*progress,4),"FF6776");
        Jewel(182+596*progress,53,12,Cream);
        foreach(int gateX in Thresholds)
            Jewel(182+596*gateX/Altar,53,9,Gold);
    }
}
