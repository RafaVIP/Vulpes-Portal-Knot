using UnityEngine;

public partial class KnotGame
{
    bool HitPlayer(int player,float protection,int damage=1)
    {
        if(IceDashing(player) || s.Enraged(Hero(player)) || flight || s.time<hurt[player] || s.flash[player]>0) return false;
        hurt[player]=s.time+protection;
        if(!s.TakeHit(Hero(player),damage)) return true;
        if(s.arena && s.levelId==3) poisonLeft=3;
        s.victim=player;
        s.injury=.42f;
        Tone(.53f);
        return true;
    }
    void BeginTransition(int mode)
    {
        if(mode==1) RestorePage(s.levelId);
        s.transition=mode;
        s.elapsed=0;
        Tone(mode==EnterArena?.32f:mode<0?.38f:1.85f);
        for(int i=0;i<party;i++) bodies[i].simulated=false;
    }
    void AdvanceTransition(float dt)
    {
        bool wasLit=LitGate;
        s.elapsed+=dt;
        if(!wasLit && LitGate) Tone(2.1f);
        if(PassageTime<(s.transition<0?1.25f:2.15f)) return;
        GameState next;
        if(s.transition<0) next=s.bonus>0 && exterior!=null?exterior:safe.snapshot.Copy();
        else if(s.transition==EnterArena) {
            next=Rules.ArenaStart(s);
            safe=new SavePoint(next);
        } else if(Cathedral) {
            endingStart=Time.unscaledTime;
            s.campaignComplete=true;
            s.transition=0;
            safe=new SavePoint(s);
            Tone(1.55f);
            return;
        } else {
            next=new GameState{levelId=s.levelId%10+1,roster=s.roster,arches=s.arches,rewards=s.rewards,shield=s.shield};
            if(practice) page=next.levelId;
            safe=new SavePoint(next);
        }
        next.fadeIn=.48f;
        Build(next);
    }
    void Present()
    {
        float strike=s.injury/.42f;
        if(strike>0 && !paused && s.transition==0)
            transform.position+=new Vector3(Mathf.Sin(s.time*93),Mathf.Cos(s.time*78),0)*(.075f*strike);
        for(int i=0;i<party;i++) {
            var skin=skins[i];
            skin.color=s.Enraged(Hero(i))?RageTint(s.time):Color.Lerp(Color.white,new Color(1,.08f,.17f),s.victim==i?strike:0);
            if(s.transition==0) continue;
            float progress=Mathf.SmoothStep(0,1,PassageTime/(s.transition<0?.69f:.94f));
            var tr=skin.transform;
            if(s.transition>0) {
                var origin=tr.position;
                if(i==0 && !Punching) {
                    float side=bodies[i].position.x>gate.transform.position.x?-1:1;
                    origin.x=bodies[i].position.x+PunchStance(side);
                }
                tr.position=Vector3.Lerp(origin,gate.transform.position,progress);
                tr.Rotate(0,0,progress*300);
                tr.localScale*=1-progress;
            } else {
                tr.localPosition+=Vector3.up*(.6f*Mathf.Sin(progress*Mathf.PI)-progress*.8f);
                tr.Rotate(0,0,progress*85);
                skin.color=s.Enraged(Hero(i))?RageTint(s.time):Color.Lerp(Color.white,Ink("F75E71"),progress);
            }
        }
        if(s.transition!=0) {
            thread.enabled=false;
            if(s.transition>0) gate.transform.localScale=Vector3.one*(3+1.2f*Mathf.Sin(Mathf.Clamp01(PassageTime)*Mathf.PI));
        }
    }
    void Feedback()
    {
        if(Punching) return;
        if(s.transition==EnterArena) { ArenaCut(); return; }
        if(s.injury>0 && s.transition==0)
            Box(new Rect(0,0,uiWidth,uiHeight),"FF123A",s.injury*.45f);
        if(s.fadeIn>0) Box(new Rect(0,0,uiWidth,uiHeight),"070616",s.fadeIn/.48f);
        if(s.transition==0 && !s.campaignComplete) return;
        bool death=s.transition<0;
        float t=s.campaignComplete?1.5f:PassageTime;
        float shade=Mathf.SmoothStep(0,1,(t-(death?0:.45f))/(death?.72f:1.05f));
        if(s.campaignComplete) shade=.8f;
        Box(new Rect(0,0,uiWidth,uiHeight),"08051A",shade);
        if(t<(death?.35f:.62f)) return;
        float y=uiHeight*.5f+18*(1-shade);
        string title=death?(solo?"Has caído":"Vínculo roto"):s.campaignComplete?"Vínculo restaurado":"Nivel completado";
        var col=death?"FF8D9C":Gold;
        TextAt(new Rect(0,y-58,uiWidth,70),title,43,col,true,true);
        TextAt(new Rect(0,y+14,uiWidth,38),s.campaignComplete?"Monserrate vuelve a dormir   ·   Bogotá está a salvo":death?(Cathedral?"Regresando a la catedral":s.arena?"Regresando al puente":s.checkpoint?"Regresando al arco":"Regresando al inicio"):titles[s.levelId-1],17,Cream,true);
        for(int i=-1;i<=1;i++) Jewel(uiWidth/2+i*24,y+67,i==0?11:5,col);
    }
    string DeviceHint()
    {
        if(s.phase==0 && s.bonus<=0 && Full && !flight && Vector2.Distance(s.position[0],new Vector2(exit,finishHeight))<4)
            return solo?"Entra en el santuario para terminar":"Entrad juntos al santuario";
        string hint=Hint();
        if(!usingPad) {
            string Skill(int hero,int slot)=>KeyLabel((solo || online || Hero(0)==hero?0:PlayerStride)+slot,true);
            return hint.Replace("Intro / G",KeyLabel(5)+" / "+KeyLabel(PlayerStride+5))
                .Replace("Vulpes 1","Vulpes "+Skill(0,0)).Replace("Panda 2","Panda "+Skill(1,1))
                .Replace("Pingüino 2","Pingüino "+Skill(2,1)).Replace("Espejo 3","Espejo "+Skill(0,2))
                .Replace("V   ",KeyLabel(FlyKey)+"   ").Replace("Tab   ",KeyLabel(ChangeHero)+"   ");
        }
        return hint.Replace("Intro / G",XboxButton(0,5)+(solo || online?"":" / "+XboxButton(1,5))).Replace("Vulpes 1","Vulpes "+XboxButton(solo || online || Hero(0)==0?0:1,0))
            .Replace("Panda 2","Panda "+XboxButton(solo || online || Hero(0)==1?0:1,1)).Replace("Pingüino 2","Pingüino "+XboxButton(solo || online || Hero(0)==2?0:1,1))
            .Replace("Espejo 3","Espejo "+XboxButton(solo || online || Hero(0)==0?0:1,2)).Replace("V   ",XboxButton(0,PadFlight)+"   ")
            .Replace("Tab   ",XboxButton(0,5)+"   ").Replace("Esc   ","Menú   ");
    }
}
