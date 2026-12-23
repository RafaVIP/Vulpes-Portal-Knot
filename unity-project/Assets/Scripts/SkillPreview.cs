using UnityEngine;

public partial class KnotGame
{
    int previewSlot=-1,previewMenu;
    float previewStart;
    float PreviewDuration=>portrait==1 && previewSlot==1?2.8f:portrait==2 && previewSlot==2?2.1f:portrait==1 && previewSlot==3?GameState.NoseRub+GameState.RageDuration:portrait==1 && previewSlot==2?specialTime[1]:portrait==0 && previewSlot==2?2.15f:portrait==0 && previewSlot==1?3.2f:previewSlot==3?specialTime[portrait]:previewSlot==0?.94f:1.24f;
    bool Previewing=>previewSlot>=0 && MenuId==previewMenu && Time.unscaledTime-previewStart<PreviewDuration;
    void Preview(int k)
    {
        previewSlot=k; previewMenu=MenuId;
        previewStart=Time.unscaledTime;
        Tone(.8f+.22f*k+.08f*portrait);
    }
    int PointedSkill()
    {
        if(!usingPad || Controller.look.sqrMagnitude<.36f) return -1;
        var direction=Controller.look.normalized;
        return Mathf.Abs(direction.x)>Mathf.Abs(direction.y)?
            (direction.x>0?0:2):(direction.y>0?1:3);
    }
    // Use the gameplay atlas directly. No physics or live game state in the lobby.
    static void Stamp(Sprite sprite,float x,float y,float w,float h,float angle=0,bool flip=false)
    {
        var old=GUI.matrix;
        if(angle!=0) RotateHud(angle,new Vector2(x,y));
        var r=sprite.rect; var t=sprite.texture;
        var uv=new Rect((flip?r.xMax:r.x)/t.width,r.y/t.height,(flip?-r.width:r.width)/t.width,r.height/t.height);
        GUI.DrawTextureWithTexCoords(new Rect(x-w*.5f,y-h*.5f,w,h),t,uv);
        GUI.matrix=old;
    }
    void ShowLinkDemo(float centre,float foot,float size,float dir,float age)
    {
        float near=centre-dir*size*.17f,far=centre+dir*size*.48f;
        float start=centre+dir*size*.14f;
        float y=foot-size*.29f;
        const float first=.23f,second=.81f,cross=1.79f;
        bool crossing=age>=cross;
        float travel=Mathf.SmoothStep(0,1,(age-1.2f)/.59f);
        float x=crossing?far-dir*size*.23f*Mathf.SmoothStep(0,1,(age-cross)/.69f)
            :Mathf.Lerp(start,near,travel);
        float scale=Mathf.Clamp01(Mathf.Abs(age-cross)/.22f);
        for(int j=0;j<2;j++) {
            float t=age-(j==0?first:second);
            if(t<0) continue;
            float dest=j==0?far:near;
            string tint=j==0?"62FAFF":"FF9858";
            float open=Mathf.SmoothStep(0,1,(t-.15f)/.24f)*Mathf.Clamp01((cross+.24f-age)/.24f);
            GUI.color=Ink(tint);
            if(t<.2f) {
                float palmX=start+(j==0?dir:-dir)*size*.54f*(glovePixel[1].x-bootPixel[1].x)/627;
                float beam=(dest-palmX)*t/.2f;
                Box(new Rect(palmX+Mathf.Min(0,beam),y-2,Mathf.Abs(beam),4),tint);
                Stamp(halo,palmX+beam,y,46,46);
            }
            Stamp(arch,dest,y,size*.31f*open,size*.59f*open);
            GUI.color=Color.white;
            Stamp(whirl,dest,y,size*.21f*open,size*.4f*open,age*210);
        }
        bool left=age<.64f?dir<0:dir>0;
        int pose=age>1.2f && age<2.48f?(int)(age*12)%6:0;
        float release=age-(age<.64f?first:second);
        if(release>=-LinkWindup && release<.31f) {
            int frame=release<-.035f || release>.235f?0:1;
            float w=size*.54f;
            float shift=(313.5f-bootPixel[frame].x)*w/627;
            Stamp(linkPoses[frame],x+(left?-shift:shift),y+(313.5f-glovePixel[1].y)*w/627,w,w,0,left);
        } else Stamp(poses[0,pose],x,y,size*.54f*scale,size*.54f*scale,0,left);
        float remaining=second+Rules.PortalCooldown-age;
        if(age>=second && remaining>0) {
            Box(new Rect(centre-size*.28f,foot-size*.8f,size*.56f,25),InkBlue,.94f,9);
            TextAt(new Rect(centre-size*.28f,foot-size*.8f,size*.56f,25),$"Recarga  {remaining:0.0} s",12,"80F8FF",true);
        }
    }
    void PreviewSlide(float centre,float foot,float size,float dir,float u)
    {
        // Slow the dash down in the gallery so the four poses are easy to see.
        float progress=(u-.12f)/.62f;
        float x=centre+dir*size*Mathf.Lerp(-.19f,.22f,Mathf.Clamp01(progress));
        if(progress<0 || progress>1.28f) {
            Stamp(poses[2,8],x,foot-size*.5f,size,size,0,dir<0);
            return;
        }
        int frame=SlideFrame(progress);
        var image=slideFrames[frame];
        float width=size*1.14f,height=width*image.bounds.size.y;
        var old=GUI.color;
        for(int i=1;i<=6;i++) {
            float v=Mathf.Repeat(progress*1.6f+i*.17f,1);
            GUI.color=new Color(.49f,.96f,1,(1-v)*Mathf.Clamp01(progress*5));
            Jewel(x-dir*size*(.24f+.36f*v),foot-size*(.03f+.1f*Mathf.Sin(v*Mathf.PI)),size*.042f,"AFFAFF");
        }
        GUI.color=old;
        Stamp(image,x,foot-height*.5f-(frame==0?size*.05f:0),width,height,0,dir<0);
    }
    static void Bottle(Vector2 centre,float h,float angle)
    {
        var matrix=GUI.matrix;
        RotateHud(angle,centre);
        void Glass(float x,float y,float w,float height,string color) =>
            Box(new Rect(centre.x+h*x,centre.y+h*y,h*w,h*height),color,1,h*.05f);
        Glass(-.09f,-.49f,.18f,.16f,"E89F53");
        Glass(-.12f,-.39f,.24f,.36f,"39BAAC");
        Glass(-.15f,-.41f,.30f,.08f,"CAFFF1");
        Glass(-.23f,-.17f,.46f,.66f,"C7FFF0");
        Glass(-.19f,-.13f,.38f,.58f,"147569");
        Glass(-.16f,-.1f,.08f,.48f,"60EAD1");
        Glass(-.22f,.04f,.44f,.25f,"FFE199");
        Jewel(centre.x,centre.y+h*.165f,h*.14f,"B33153");
        GUI.matrix=matrix;
    }
    static void ShatterBottle(Vector2 to,float size,float age)
    {
        float t=(age-GameState.BottleContact)/.36f;
        if(t<0 || t>=1) return;
        if(t<.4f) Jewel(to.x,to.y,size*.22f*(1-t/.4f),"FFF4BC");
        for(int j=0;j<9;j++) {
            float angle=j*Mathf.PI*2/9;
            var p=to+size*(new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*(.06f+t*.43f)+Vector2.up*t*t*.27f);
            Jewel(p.x,p.y,size*.085f*(1-t),j%3==0?"FFDA78":"8AFFE2");
        }
    }
    void ShowBottle()
    {
        Vector2 ScreenPoint(Vector2 pos) {
            var p=view.WorldToViewportPoint(pos);
            return new Vector2(p.x*uiWidth,(1-p.y)*uiHeight);
        }
        float unit=uiHeight/(2*view.orthographicSize);
        if(s.bottleHit && s.bottleEnd>s.time)
            ShatterBottle(ScreenPoint(s.bottleImpact),unit*1.6f,s.BottleAge);
        if(s.foes==null) return;
        foreach(var f in s.foes) {
            if(f.hp<=0 || !f.Stunned(s.time)) continue;
            var p=ScreenPoint(f.pos+Vector2.up*1.16f);
            for(int j=0;j<3;j++) {
                float a=s.time*8+j*2*Mathf.PI/3;
                Jewel(p.x+unit*.38f*Mathf.Cos(a),p.y+unit*.09f*Mathf.Sin(a),unit*.14f,"FFE083");
            }
        }
    }
    void Demonstrate(float x,float foot,float height)
    {
        int hero=portrait,k=previewSlot;
        float age=Time.unscaledTime-previewStart;
        float u=Mathf.Clamp01(age/PreviewDuration);
        bool pair=PickingPair,flip=pair && picker==0;
        float dir=flip?-1:1;
        float unit=height/280;
        float centre=x+(pair?dir*69:-22)*unit;
        float size=(pair?203:254)*unit;
        float y=foot-size*.49f;
        float reach=Mathf.Min(161*unit,flip?centre-uiWidth*.405f:uiWidth-centre-20);
        var old=GUI.color;
        if(pair) {
            int partner=Rules.Hero(selection,1-picker);
            var tex=duo[partner];
            float h=height*.87f,w=h*tex.width/tex.height;
            GUI.color=new Color(.84f,.81f,1,.82f);
            GUI.DrawTextureWithTexCoords(new Rect(x-dir*77*unit-w/2,foot-h,w,h),tex,
                flip?new Rect(0,0,1,1):new Rect(1,0,-1,1));
            GUI.color=old;
        }
        float arc=Mathf.Sin(Mathf.PI*u);
        Color tint=Ink(accents[hero]);
        GUI.color=tint;
        Stamp(halo,centre,y,size*1.55f,size*1.55f);
        GUI.color=old;
        if(hero==2 && k==2) {
            float t=Mathf.Clamp01((age-.72f)/HeroStats.GlideSeconds);
            float rise=age<.5f?.22f*Mathf.Sin(age*4):age<.72f?.2f+.27f*(age-.5f)/.22f:
                .47f*(1-Mathf.SmoothStep(0,1,(age-1.72f)/.38f));
            float w=size*.78f;
            float px=centre+dir*size*(t-.5f)*.43f;
            float py=foot-w*.5f-size*rise;
            if(t>0 && t<1) for(int j=1;j<=5;j++)
                Jewel(px-dir*w*(.33f+j*.067f),py+w*(.13f+.06f*Mathf.Sin(age*13+j)),9-j,"8AEEFF");
            Stamp(poses[2,t>0 && t<1?WingPose(1-t):age<1.72f?6:7],px,py,w,w,0,flip);
            return;
        }
        if(hero==1 && k==1) {
            bool hit=age<1.4f;
            float elapsed=(hit?age:age-1.4f)*.6f;
            float w=size*.84f;
            var sprite=BottlePose(elapsed,hit,out float offset,out float tilt);
            float h=w*sprite.bounds.size.y;
            var point=new Vector2(centre+dir*w*.62f,foot-w*.47f);
            if(hit) {
                bool stunned=elapsed>=GameState.BottleContact;
                Stamp(enemies[2,stunned?3:0],point.x,point.y,w*.39f,w*.39f,stunned?12:0);
            }
            Stamp(sprite,centre+dir*w*offset,foot-h*.5f,w*sprite.bounds.size.x,h,-dir*tilt,flip);
            if(hit) ShatterBottle(point,w,elapsed);
            return;
        }
        if(hero==2 && k==1) { PreviewSlide(centre,foot,size,dir,u); return; }
        if(hero==0 && k==2) { MirrorPreview(centre,foot,size,dir,age); return; }
        if(hero==0 && k==1) {
            ShowLinkDemo(centre,foot,size,dir,age);
            return;
        }
        if(hero==1 && k==3) {
            int frame=RageFrame(age);
            if(frame==3) {
                GUI.color=Ink("FF263E");
                Stamp(halo,centre,y,size*1.6f,size*1.6f);
                GUI.color=RageTint(age);
            }
            Stamp(rageFrames[frame],centre,y,size,size,0,flip);
            GUI.color=old;
            return;
        }
        if(k==0 || k==(hero==1?2:3)) {
            bool ultimate=k!=0;
            int pose=CombatPose(hero,ultimate,ultimate?age:u*Swing);
            bool spin=hero==1 && ultimate && age>.5f;
            float turn=Mathf.Cos((age-.5f)*20);
            float w=spin?size*(.44f+.56f*Mathf.Abs(turn)):size;
            if(ultimate && hero==0) {
                PreviewBeam(centre-dir*size*.09f,foot,size,dir,age,flip);
                return;
            }
            Stamp(strikes[hero,pose],centre,y,w,size,0,spin?turn<0:flip);
            if(hero==2) {
                float t=Mathf.Clamp01((u-(ultimate?0:.41f))/(ultimate?.3f:.56f));
                if(ultimate || t>0) {
                    float travel=ultimate?reach*.72f*t:size*.28f+t*(reach-size*.28f);
                    float side=ultimate?78*unit:51*unit;
                    var rect=new Rect(centre+dir*travel-side/2,y-side/2+(ultimate?size*.32f-110*unit*t*(1-t)*4:-30*unit*t),side,side);
                    if(ultimate) GUI.DrawTexture(rect,snowMascot.texture);
                    else GUI.DrawTextureWithTexCoords(rect,spells,new Rect(.5f,.5f,.25f,.5f));
                }
                if(ultimate) {
                    GUI.color=new Color(1,1,1,.7f*arc);
                    GUI.DrawTexture(new Rect(x-height*.65f,foot-height,height*1.3f,height),frost);
                    GUI.color=old;
                    for(int n=0;n<32;n++) Jewel(x+Mathf.Sin(n*37)*height*.6f,foot-Mathf.Repeat(n*42-age*120,height),4,"D6FFFF");
                }
            } else if(spin || !ultimate && u>.2f) {
                GUI.color=Color.white;
                Stamp(spin?roseSpin:hero==0?crescent:jadeBlade,centre,y,size*1.26f,size*(spin?.51f:1.12f),
                    spin?14*Mathf.Sin(16*age):dir*(hero==0?u*410:u*155-80),spin?turn<0:flip);
            }
        } else {
            float px=centre,py=y;
            if(k==1 || hero==2) px+=dir*(hero==2 && k==2?-1:1)*size*.22f*arc;
            if(hero==2 && k==2) py-=size*.25f*arc;
            int frame=k==2?(hero==2?6:8):(int)(u*17)%6;
            if(k==1 && hero!=1) for(int j=3;j>0;j--) {
                GUI.color=new Color(tint.r,tint.g,tint.b,.17f*arc);
                Stamp(poses[hero,frame],px-dir*j*14*unit,py,size,size,0,flip);
            }
            GUI.color=old;
            Stamp(poses[hero,frame],px,py,size,size,0,flip);
            if(k==2 || hero==1 && u>.53f) {
                GUI.color=hero==1?Ink("ABFF9D"):tint;
                float scale=size*(.52f+.81f*arc);
                Stamp(shock,px,hero==1 && k==1?foot-15:py,scale,hero==1 && k==1?scale*.25f:scale);
                GUI.DrawTexture(new Rect(px-scale/2,py-scale/2,scale,scale),orbit);
            }
        }
        GUI.color=old;
    }
}
