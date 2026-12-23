using UnityEngine;

public partial class KnotGame
{
    // Evaluate once per actor from the skill clock. All offsets are in cell units.
    public readonly struct SkillMotion
    {
        readonly int hero,slot,frame;
        readonly float lean,lift,arm,trail,curl;
        readonly Vector2 socket;
        public readonly bool active;

        static float Pulse(float t,float start,float peak,float end) =>
            Mathf.SmoothStep(0,1,Mathf.InverseLerp(start,peak,t))*
            Mathf.SmoothStep(1,0,Mathf.InverseLerp(peak,end,t));

        public SkillMotion(int hero,int slot,int frame,float age)
        {
            this.hero=hero;
            this.slot=slot;
            this.frame=frame;
            active=true;
            socket=Vector2.zero;
            float t=Mathf.Max(0,age);
            float impact=hero==0?slot switch {0=>.115f,1=>LinkWindup,2=>.34f,_=>Release}:
                hero==1?slot switch {0=>.15f,1=>.34f,2=>.5f,_=>GameState.NoseRub}:
                slot switch {0=>.19f,1=>.075f,2=>HeroStats.WingJump,_=>.16f};
            float duration=hero==0?slot switch {0=>Swing,1=>LinkDuration,2=>1.4f,_=>BeamDuration}:
                hero==1?slot switch {0=>Swing,1=>.74f,2=>specialTime[1],_=>1.15f}:
                slot switch {0=>Swing,1=>HeroStats.DashSeconds+.1f,2=>HeroStats.WingJump+HeroStats.GlideSeconds,_=>SnowDuration};
            float wind=Pulse(t,0,impact*.62f,impact);
            float strike=Pulse(t,impact*.65f,impact+.025f,Mathf.Min(duration,impact+.24f));
            float settle=Pulse(t,impact+.055f,impact+.15f,Mathf.Min(duration,impact+.37f));
            float hold=Pulse(t,impact,Mathf.Min(duration-.05f,impact+.26f),duration);
            float ripple=hold*Mathf.Sin(11*t);
            lean=-.028f*wind+.043f*strike-.014f*settle;
            lift=-.026f*wind+.017f*strike-.012f*settle+.009f*ripple;
            arm=.16f*wind-.19f*strike+.064f*settle;
            trail=-.11f*wind+.16f*strike-.083f*settle+.033f*ripple;
            curl=.1f*Pulse(t,impact,impact+.095f,impact+.24f)-.06f*settle;
            if(hero==0) {
                if(slot==0) {
                    float sweep=Mathf.Clamp01(t/Swing);
                    trail+=.12f*Mathf.Sin(sweep*2*Mathf.PI);
                    curl+=.10f*Mathf.Sin(sweep*2*Mathf.PI-.65f);
                } else if(slot==1) {
                    socket=new Vector2(glovePixel[frame].x,FoxCell-glovePixel[frame].y)/FoxCell;
                    lift+=frame==2?.03f*strike:frame==3?-.04f*strike:0;
                } else if(slot==2) {
                    lean+=.016f*hold;
                    trail+=.046f*hold;
                } else {
                    socket=(new Vector2(164,FoxCell-292)+palm[frame])/FoxCell;
                    lean=-.038f*strike+.014f*hold;
                    curl+=.055f*hold*Mathf.Sin(t*18);
                }
            } else if(hero==1) {
                if(slot==1) {
                    float sip=Pulse(t,0,.34f,.74f);
                    lean=-.024f*sip;
                    arm=.29f*sip;
                } else if(slot==2) {
                    float spin=Mathf.Sin((t-.5f)*20)*hold;
                    lift+=.022f*spin;
                    trail+=.13f*spin;
                } else if(slot==3) {
                    arm+=.16f*wind*Mathf.Sin(t*29);
                    lift+=.035f*strike;
                }
            } else if(slot==1) {
                lift-=.045f*strike;
                lean+=.035f*strike;
            } else if(slot==2) {
                float flap=Mathf.Sin((duration-t)*26);
                arm=.28f*flap;
                lift=.024f*flap;
                trail=-.095f*flap;
            } else if(slot==3) {
                arm+=.12f*ripple;
                lift+=.019f*hold;
            }
        }

        static float Weight(float a,float b,float x) =>
            Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,x));

        static Vector2 Rotate(Vector2 p,float x,float y,float angle)
        {
            var d=p-new Vector2(x,y);
            return angle*(new Vector2(-d.y,d.x)-.5f*angle*d);
        }

        public Vector2 Point(Vector2 p)
        {
            if(!active || p.y<=.09f) return p;
            float body=Weight(.09f,.61f,p.y);
            Vector2 delta=new Vector2(lean,lift)*body;
            float hand=Weight(.57f,.85f,p.x)*Weight(.86f,.65f,p.y)*Weight(.14f,.4f,p.y);
            delta+=Rotate(p,.62f,.48f,arm*hand);
            if(hero==0) {
                // In cells 1 and 2 of the sweep the tail crosses in front,
                // then arcs over the ears. The other rows keep it behind.
                bool front=slot==0 && frame==1, overhead=slot==0 && frame==2;
                float mask=front?Weight(.50f,.76f,p.x)*Weight(.18f,.36f,p.y):
                    overhead?Mathf.Max(Weight(.64f,.81f,p.y),Weight(.48f,.24f,p.x)*Weight(.32f,.6f,p.y)):
                    Weight(.42f,.26f,p.x)*Weight(.12f,.36f,p.y);
                float side=front?-1:1;
                Vector2 tail=Rotate(p,.38f,.34f,side*trail);
                tail+=Rotate(p,front?.7f:.23f,.53f,side*curl)*Weight(.34f,.7f,p.y);
                delta=Vector2.Lerp(delta,tail,mask);
                // The portal and beam effects use the original palm coordinates.
                if(slot==1 || slot==3) delta*=Weight(.0025f,.0256f,(p-socket).sqrMagnitude);
            } else {
                float cloth=Weight(.44f,.13f,p.x)*Weight(.15f,.43f,p.y);
                delta+=Rotate(p,.46f,.57f,trail*cloth);
                if(hero==2 && slot==2) delta+=Rotate(p,.42f,.5f,-arm*cloth);
            }
            return p+delta;
        }
    }

    SkillMotion CurrentSkill(int i,int h,Sprite sprite,int motionFrame)
    {
        var a=s.arts[h];
        if(a.left>0 && a.owner==i) {
            float age=(a.special?specialTime[h]:Swing)-a.left;
            int slot=a.special?(h==1?2:3):0;
            int frame=h==0 && a.special?BeamPose(age):CombatPose(h,a.special,age);
            if(sprite==(h==0 && a.special?casting[frame]:strikes[h,frame]))
                return new SkillMotion(h,slot,frame,age);
        }
        if(h==0) {
            if(CastingLink(i) && sprite==linkPoses[CurrentGlove])
                return new SkillMotion(0,1,CurrentGlove,LinkDuration-s.linkPoseLeft);
            float age=1.4f-s.mirror;
            if(MirrorActive(i) && sprite==guardFrames[GuardFrame(age)])
                return new SkillMotion(0,2,GuardFrame(age),age);
        } else if(h==1) {
            if(s.WindingUp || s.Enraged(1)) {
                float age=s.WindingUp?GameState.NoseRub-s.rubLeft:
                    GameState.NoseRub+Mathf.Max(0,GameState.RageDuration-s.rageLeft);
                for(int j=0;j<4;j++) if(sprite==rageFrames[j]) return new SkillMotion(1,3,j,age);
            }
            if(s.tonicLeft>2.26f && (motionFrame>=0 || sprite==cast[1]))
                return new SkillMotion(1,1,0,3-s.tonicLeft);
        } else {
            for(int j=0;j<4;j++) if(sprite==slideFrames[j])
                return new SkillMotion(2,1,j,HeroStats.DashCooldown-s.cooldown[i*4+1]);
            if(s.wingOwner==i && s.wingLeft>0 && motionFrame>=0)
                return new SkillMotion(2,2,motionFrame,HeroStats.WingJump+HeroStats.GlideSeconds-s.wingLeft);
        }
        return default;
    }
}
