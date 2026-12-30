using UnityEngine;
using static LastPursuit;

public partial class KnotGame
{
    Sprite inferno;
    Sprite naveThorn;
    bool firstOnLeft;
    void Thorn(float x,float y,float angle) {
        if(!naveThorn) naveThorn=Effect(32,48,(u,v)=>{
            float d=Mathf.Abs(u-15.5f);
            if(d>v*.33f+.5f) return Color.clear;
            if(d>v*.33f-2 || v<9) return Ink("FFF4BA");
            return u<16?Ink("FFB65B"):Ink("D83A33");
        });
        Stamp(naveThorn,x+10*Mathf.Sin(angle*Mathf.Deg2Rad),y-10*Mathf.Cos(angle*Mathf.Deg2Rad),17,24,angle);
    }
    void DrawNaveHazards(LastPursuit c,float left,float t,float floor) {
        for(int j=0;j<Rams.Length;j++) {
            float x=Rams[j]-left;
            if(x< -60 || x>1020) continue;
            float y=floor-RamTip(j,t)-22;
            Box(new Rect(x-22,0,44,y),"22162E");
            for(float v=y-126;v>0;v-=26) Box(new Rect(x-24,v,48,7),"8F5754");
            Box(new Rect(x-45,y-119,90,119),"3D223A",1,8);
            Box(new Rect(x-39,y-108,78,96),"7B3C45",1,7);
            Box(new Rect(x-34,y-101,68,82),"29172D",1,4);
            for(int k=0;k<2;k++) Box(new Rect(x-47,y-116+k*106,94,10),"F1AD61",1,3);
            Jewel(x,y-61,49,"AC4952");Jewel(x,y-61,37,"33142B");
            bool down=RamTip(j,t+.05f)<RamTip(j,t);
            Ember(x,y-61,78,down?"FF2E39":"D88332");
            Jewel(x,y-61,down?24:12,Cream);
            for(int k=-2;k<=2;k++) Thorn(x+k*17,y,180);
            if(down) Box(new Rect(x-45,floor-4,90,4),"FF4343");
        }
        for(int j=0;j<Casters.Length;j++) {
            float x=Casters[j]-left;
            if(x< -50 || x>1500) continue;
            float age=c.volley[j], y=floor-184+7*Mathf.Sin(4*t+j);
            bool charging=age>0 && age<AimTime;
            if(charging) {
                Ember(x,y,150,"F0297B");
                for(int n=1;n<=12;n++) {
                    var dot=Orb(j,AimTime+n*.046f);
                    Jewel(dot.x-left,floor-dot.y,4,"FF8499");
                }
            }
            float pulse=2*Mathf.Sin(t*4+j);
            Stamp(enemies[2,charging?1:age>=AimTime?2:0],x,y,83-pulse,83+pulse,4*Mathf.Sin(t*3+j),true);
            if(age<AimTime) continue;
            for(int n=5;n>=0;n--) {
                var q=Orb(j,Mathf.Max(AimTime,age-n*.017f));
                Ember(q.x-left,floor-q.y,82-9*n,"FD1E59");
                Jewel(q.x-left,floor-q.y,17-2*n,n==0?Cream:"F35757");
            }
        }
    }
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
    Sprite mesiferCasting;
    readonly Sprite[,] victory=new Sprite[3,2];

    void Colossus(float x,float y,float t) {
        if(!mesiferCasting) {
            var atlas=Resources.Load<Texture2D>("Mesifer");
            int z=atlas.width/2;
            mesiferCasting=Sprite.Create(atlas,new Rect(z,z,z,z),Vector2.one*.5f,z,0,SpriteMeshType.FullRect);
        }
        float bob=9*Mathf.Sin(t*2.3f);
        Ember(x,y,690,"B70F48");
        Stamp(mesiferCasting,x,y+bob,547,547,1.6f*Mathf.Sin(t*1.4f));
        for(int side=-1;side<=1;side+=2) {
            float palm=x+side*148,py=y+bob-171;
            Ember(palm,py,148+28*Mathf.Sin(t*7+side),"FF417E");
            for(int j=0;j<12;j++) {
                float v=Mathf.Repeat(t*.9f+j/12f,1);
                Jewel(palm+30*Mathf.Cos(j*5+t*4),py-62*v,7*(1-v),j%2==0?Cream:Rose);
            }
        }
    }
    void RaiseBook(LastPursuit c,float altar) {
        if(!victory[0,0]) {
            var atlas=Resources.Load<Texture2D>("BookVictory");
            for(int h=0;h<3;h++) for(int frame=0;frame<2;frame++) {
                var cell=new Rect(h*512,frame==0?556:0,512,frame==0?468:556);
                victory[h,frame]=Sprite.Create(atlas,cell,Vector2.one*.5f,512,0,SpriteMeshType.FullRect);
            }
        }
        float t=c.age, zoom=Mathf.SmoothStep(0,1,t/.82f);
        float lift=Mathf.SmoothStep(0,1,(t-.82f)/.42f);
        float x=Mathf.Lerp(altar,480,zoom);
        float bounce=Mathf.Max(0,Mathf.Sin((t-1.02f)*8))*Mathf.Exp(-Mathf.Max(0,t-1.02f)*1.65f);
        if(t<1.02f) bounce=0;
        float foot=444-31*zoom-72*bounce;
        Box(new Rect(0,0,960,560),"120822",.78f*zoom);
        Ember(x,foot-147,580*zoom,"B26831");
        for(int j=0;j<60;j++) {
            float u=Mathf.Repeat(j*.319f+t*.28f,1);
            float spread=(120+310*u)*Mathf.Sin(j*139.3f);
            Jewel(x+spread,442-u*425,zoom*(2+6*Mathf.Sin(u*3.14f)),j%4==0?Gold:WeaveColor(j%3));
        }
        for(int i=0;i<party;i++) {
            int h=c.team[i].hero;
            float cx=x+(solo?0:(i==0?-1:1)*Mathf.Lerp(42,138,zoom));
            float w=82+176*zoom;
            float height=w*(t<1.02f?468:556)/512;
            float tilt=lift*3*Mathf.Sin(t*6+i);
            float cy=foot-height*.5f+15*Mathf.Sin(Mathf.PI*lift);
            Ember(cx,foot-height*(.34f+.52f*lift),195+110*lift,"FFCF64");
            Stamp(victory[h,t<1.02f?0:1],cx,cy,w,height,tilt);
        }
        if(t>1.05f) {
            float burst=Mathf.Min(1,(t-1.05f)/1.35f);
            for(int j=0;j<54;j++) {
                float a=j*2.4f,r=burst*(230+j%6*36);
                Jewel(x+r*Mathf.Cos(a),210+r*Mathf.Sin(a)+128*burst*burst,11*(1-burst),j%2==0?Gold:Cream);
            }
            TextAt(new Rect(0,445,960,54),solo?"¡Recuperaste el Libro de los Nudos!":"¡Recuperasteis el Libro de los Nudos!",25,Gold,true,true);
        }
        Box(new Rect(0,0,960,560),"10091D",Mathf.Clamp01((t-3.1f)*2));
    }
    void Abduction(float t) {
        float grab=Mathf.SmoothStep(0,1,(t-1.1f)/1.3f),pull=Mathf.SmoothStep(0,1,(t-2.65f)/1.45f);
        float y=-240+354*grab-125*pull;
        Colossus(719,302,t);
        float hand=343+12*Mathf.Sin(t*1.9f);
        Ember(hand,y+144,260*grab,"FF356B");
        Stamp(rigArt[1,2],hand,y,200,468,-5+4*Mathf.Sin(t));
        float center=hand-36;
        float size=192*Mathf.SmoothStep(0,1,(t-1.85f)/.82f);
        if(size>1) HellGate(center,y+191,size,t);
        for(int i=0;i<party;i++){
            float x=Mathf.Lerp(330-i*95,center,pull),py=Mathf.Lerp(424,y+191,pull);
            Ember(x,py,146,"FF9254");
            Stamp(poses[Hero(i),6],x,py,92*(1-pull),92*(1-pull),pull*480);
        }
        Box(new Rect(0,470,960,90),"10091F",.91f);
        TextAt(new Rect(0,473,960,28),"M E S S I F E R",14,Rose,true);
        TextAt(new Rect(0,500,960,38),solo?"¿Pensaste que me habías derrotado?":"¿Pensasteis que me habíais derrotado?",25,Cream,true,true);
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
        if(end<1220 && c.stage!=Taken) {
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
        DrawNaveHazards(c,left,t,floor);
        for(int j=0;j<Pits.Length;j++){
            float start=Pits[j]-left;
            if(start< -850 || start>990) continue;
            float width=Landing(j,Heights[j].Length-1)+105-Pits[j];
            Box(new Rect(start,floor,width,116),"6B122C");
            for(float u=9;u<width;u+=18) {
                Thorn(start+u,floor+3,0);
                Jewel(start+u,floor+19+3*Mathf.Sin(t*7+u),11,"FF582F");
            }
            for(int k=0;k<Heights[j].Length;k++){
                int id=j*5+k;
                float x=DeckX(j,k,t)-left;
                float dt=c.fall[id]==0?0:Mathf.Max(0,t-c.fall[id]-.86f);
                float y=floor-DeckY(j,k,t)+850*dt*dt;
                if(y>580) continue;
                if(c.fall[id]>0) x+=Mathf.Sin(t*53)*3;
                string trim=c.fall[id]>0?"FF354A":Fragile(j,k)?"F2A257":"FBEAC5";
                Box(new Rect(x-75,y,150,28),"311D37",1,6);
                Box(new Rect(x-75,y,150,5),trim,1,2);
                for(int n=-2;n<=2;n++) Jewel(x+30*n,y+16,9,trim);
                Thorn(x-75,y+15,-90);Thorn(x+75,y+15,90);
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
            if(!paused && !lost && x<960 && Event.current.type==EventType.Repaint)
                PaintEnemyPlate(new Rect(Mathf.Clamp(x-54,4,848),floor-(warning?138:101),108,PlateHeight),monsters[j%2],1);
            bool right=c.facingRight[j];
            if(warning) {
                Ember(x,floor-40,140,"FF1733");
                TextAt(new Rect(x-16,floor-112,32,42),"!",26,Gold,true);
            }
            float stride=Mathf.Sin(j+(j%2==0?17:9)*t);
            float bounce=j%2==0?4*stride:2*stride*stride;
            Stamp(enemies[j%2,warning?1:c.alert[j]>.36f?2:0],x,floor-29-bounce,
                79-2*stride,79+2*stride,(right?1:-1)*(warning?-10:3*stride),!right);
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
            if(c.stage==Taken) {
                RaiseBook(c,end);
                if(c.age<1.05f) ChaseGuide(c);
                return;
            }
            float y=floor-108+7*Mathf.Sin(t*4);
            Ember(end,y,250,"FFF077");
            GUI.DrawTexture(new Rect(end-58,y-33,116,66),codex);
        }
        Vector2 first=default,second=default;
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
                x=Mathf.Lerp(x,p.origin-left,p.warp/.29f);
            }
            if(x>910 && !solo) {
                x=903;
                TextAt(new Rect(800,99+i*32,145,30),"P"+(i+1)+"  ·  Adelante",14,Gold,true);
            }
            if(i==0) first=new Vector2(x,y);
            else second=new Vector2(x,y);
        }
        float scale=1;
        if(!solo) {
            if(Mathf.Abs(first.x-second.x)>8) firstOnLeft=first.x<second.x;
            scale=SpaceRunners(ref first,ref second,c.team[0],c.team[1],firstOnLeft);
        }
        for(int i=0;i<party;i++){
            var p=c.team[i];
            var point=i==0?first:second;
            float x=point.x,y=point.y+34*(1-scale);
            if(p.warp>0) Ember(x,y,148*scale,"F877FC");
            if(p.change>0) Ember(x,y,170*scale,WeaveColor(p.hero));
            int frame=!p.ground?6:1+(int)(t*11)%5;
            if(p.dash>0) Stamp(slideFrames[2],x,y+12*scale,92*scale,60*scale);
            else if(p.slash>0) Stamp(strikes[1,(int)(t*14)%4],x+19*scale,y-10*scale,132*scale,101*scale);
            else Stamp(poses[p.hero,frame],x,y,81*scale,81*scale,p.warp*1000);
        }
        if(!solo) {
            for(int i=0;i<2;i++) {
                var tag=RunnerLabel(first,second,i);
                Box(tag,"10091E",.88f,9);
                TextAt(tag,i==0?"P1":"P2",14,i==0?Gold:Cream,true,true);
            }
        }
        Firewall(t);
        ChaseGuide(c);
        if(c.stage==Burned) {
            Box(new Rect(0,0,960,560),"120822",Mathf.Clamp01(c.age*1.7f));
            TextAt(new Rect(0,239,960,80),"La página vuelve a empezar",25,Gold,true,true);
        }
    }
    // Only the presentation moves. Leave the collision points and portal destinations intact.
    public static float SpaceRunners(ref Vector2 a,ref Vector2 b,Runner p,Runner q,bool firstLeft) {
        if(p.hero!=q.hero) return 1;
        float dx=Mathf.Abs(a.x-b.x),dy=Mathf.Abs(a.y-b.y);
        float span=p.slash>0 || q.slash>0?134:p.dash>0 || q.dash>0?94:84;
        float proximity=1-Mathf.SmoothStep(0,1,Mathf.Max(dx/span,dy/90));
        float scale=1-.16f*proximity;
        float gap=span*scale*(1-Mathf.SmoothStep(0,1,(dy-54)/36));
        if(dx>=gap) return scale;
        float half=gap*.5f;
        float mid=Mathf.Clamp((a.x+b.x)*.5f,half+46,914-half);
        a.x=mid+(firstLeft?-half:half);
        b.x=mid+(firstLeft?half:-half);
        return scale;
    }
    // Use the rendered positions, including the transit between portal mouths.
    public static Rect RunnerLabel(Vector2 first,Vector2 second,int index) {
        var point=index==0?first:second;
        if(Mathf.Abs(first.x-second.x)<44 && Mathf.Abs(first.y-second.y)<104) {
            bool left=index==0?first.x<=second.x:first.x>second.x;
            float mid=Mathf.Clamp((first.x+second.x)*.5f,42,918);
            point.x=mid+(left?-22:22);
            point.y=Mathf.Min(first.y,second.y);
        }
        return new Rect(Mathf.Clamp(point.x-19,2,920),Mathf.Max(72,point.y-73),38,23);
    }
    void ChaseGuide(LastPursuit c) {
        float progress=c.Progress(party);
        Box(new Rect(150,16,660,53),"10091E",.91f,18);
        TextAt(new Rect(156,18,648,29),"III     /     LA ÚLTIMA PÁGINA                                      "+Mathf.FloorToInt(progress*100)+" %",15,Gold,true,true);
        Box(new Rect(182,51,596,4),"52324C");
        Box(new Rect(182,51,596*progress,4),"FF6776");
        Jewel(182+596*progress,53,12,Cream);
        foreach(int gateX in Thresholds)
            Jewel(182+596*gateX/Altar,53,9,Gold);
    }
}
