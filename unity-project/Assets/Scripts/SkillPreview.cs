using UnityEngine;

public partial class KnotGame
{
    int previewSlot=-1,previewMenu;
    float previewStart;
    float PreviewDuration=>previewSlot==3?specialTime[portrait]:previewSlot==0?.94f:1.24f;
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
        if(angle!=0) GUIUtility.RotateAroundPivot(angle,new Vector2(x,y));
        var r=sprite.rect; var t=sprite.texture;
        var uv=new Rect((flip?r.xMax:r.x)/t.width,r.y/t.height,(flip?-r.width:r.width)/t.width,r.height/t.height);
        GUI.DrawTextureWithTexCoords(new Rect(x-w*.5f,y-h*.5f,w,h),t,uv);
        GUI.matrix=old;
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
        if(k==0 || k==3) {
            bool ultimate=k==3;
            int pose=CombatPose(hero,ultimate,ultimate?age:u*Swing);
            bool spin=hero==1 && ultimate && age>.5f;
            float turn=Mathf.Cos((age-.5f)*20);
            float w=spin?size*(.44f+.56f*Mathf.Abs(turn)):size;
            if(ultimate && hero==0) {
                Stamp(cast[0],centre,y,size,size,0,flip);
                float mouth=centre+dir*size*.31f;
                float open=Mathf.Clamp01(Mathf.Min(age,1.05f-age)*7);
                Stamp(arch,mouth,y,68*unit*open,130*unit*open);
                Stamp(whirl,mouth,y,62*unit*open,100*unit*open,age*220);
                if(age>.18f) {
                    float length=reach-size*.31f+18*unit;
                    Stamp(lightRays[(int)(age*36)%4],mouth+dir*length/2,y,length,51*unit*open,0,flip);
                    Stamp(halo,mouth,y,92*unit,92*unit);
                }
                return;
            }
            Stamp(strikes[hero,pose],centre,y,w,size,0,spin?turn<0:flip);
            if(hero==2) {
                float t=Mathf.Clamp01((u-(ultimate?0:.41f))/(ultimate?.3f:.56f));
                if(ultimate || t>0) {
                    float travel=ultimate?reach*.72f*t:size*.28f+t*(reach-size*.28f);
                    float side=ultimate?78*unit:51*unit;
                    var rect=new Rect(centre+dir*travel-side/2,y-side/2+(ultimate?size*.32f-110*unit*t*(1-t)*4:-30*unit*t),side,side);
                    GUI.DrawTextureWithTexCoords(rect,spells,new Rect(ultimate?.75f:.5f,.5f,.25f,.5f));
                }
                if(ultimate) {
                    GUI.color=new Color(1,1,1,.7f*arc);
                    GUI.DrawTexture(new Rect(x-height*.65f,foot-height,height*1.3f,height),frost);
                    GUI.color=old;
                    for(int n=0;n<32;n++) Jewel(x+Mathf.Sin(n*37)*height*.6f,foot-Mathf.Repeat(n*42-age*120,height),4,"D6FFFF");
                }
            } else if(spin || !ultimate && u>.2f) {
                GUI.color=spin?Ink("FFAFE1"):hero==0?tint:Ink("C8FF7D");
                Stamp(crescent,centre,y,size*1.26f,size*(spin?.51f:1.12f),
                    spin?14*Mathf.Sin(16*age):dir*(hero==0?u*410:u*155-80),spin?turn<0:flip);
            }
        } else {
            float px=centre,py=y;
            if(k==1 && hero==1) py-=size*.32f*Mathf.Sin(Mathf.PI*Mathf.Min(u/.56f,1));
            else if(k==1 || hero==2) px+=dir*(hero==2 && k==2?-1:1)*size*.22f*arc;
            if(hero==2 && k==2) py-=size*.25f*arc;
            int frame=k==1 && hero==1?(u<.28f?6:u<.56f?7:8):k==2?(hero==2?6:8):(int)(u*17)%6;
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
