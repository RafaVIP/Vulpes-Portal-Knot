using UnityEngine;

public partial class KnotGame
{
    Transform deckRoot;
    SpriteRenderer[] floorVents;
    const float AlarmSeconds=1.55f;
    public static bool StartCollapse(Foe boss,int players,float clock)
    {
        float half=MesiferLife(players)*.5f;
        if(!boss.mesifer || boss.hp<=0 || boss.hp>half || boss.collapseAt>0) return false;
        boss.collapseAt=clock+AlarmSeconds;
        // Regeneration must not undo the second phase or the final seal.
        boss.recoveryCap=boss.Warded?boss.sealLife:half;
        return true;
    }
    public static bool DeckGone(Foe boss,float clock) =>
        boss.hp>0 && boss.collapseAt>0 && clock>=boss.collapseAt;
    static float FloorCycle(int level,float t) =>
        Mathf.Repeat(t,level==3?8.1f:level==7?6.9f:5.8f);
    string FloorAlert()
    {
        var f=s.foes[0];
        if(f.hp<=0) return "";
        if(Cathedral && f.collapseAt>0)
            return DeckGone(f,s.weatherTime)?"":"¡El suelo se rompe! Sube a una isla";
        float t=FloorCycle(s.levelId,s.weatherTime);
        if(t<3 || t>3+AlarmSeconds+1.22f) return "";
        return Cathedral?"¡Lava! Sube a las gradas":Grove?"¡Raíces! Busca altura":"¡Veneno! Sube a una plataforma";
    }
    void MakeArenaFloor()
    {
        if(!s.arena) return;
        if(!thorns) Stonework();
        if(!Cathedral) Rock(0,2.22f,2.35f);
        floorVents=new SpriteRenderer[22];
        for(int j=0;j<floorVents.Length;j++) {
            var r=floorVents[j]=Shape("Aviso de suelo",default,1,1,"FFFFFF",3);
            r.enabled=false;
        }
    }
    void ArenaFloor(bool simulate)
    {
        if(!s.arena) return;
        var f=s.foes[0];
        float t=s.weatherTime;
        bool gone=Cathedral && DeckGone(f,t);
        bool breaking=Cathedral && f.hp>0 && f.collapseAt>t;
        if(Cathedral) {
            surfaces[0].solid.enabled=!gone;
            float fall=gone?Mathf.Clamp01((t-f.collapseAt)*2):0;
            deckRoot.localPosition=new Vector2(breaking?.06f*Mathf.Sin(t*61):0,-6*fall*fall);
            deckRoot.gameObject.SetActive(fall<1);
        }
        float phase=FloorCycle(s.levelId,t)-3-AlarmSeconds;
        bool show=f.hp>0 && !gone && (breaking || phase>=-AlarmSeconds && phase<1.22f);
        bool live=show && !breaking && phase>=0;
        float height=live?Mathf.SmoothStep(0,1,Mathf.Min(phase,1.22f-phase)*6):0;
        if(simulate) {
            if(height>.3f) for(int i=0;i<party;i++) {
                var p=s.position[i];
                if(p.y>=0 && p.y<.48f+height && s.reflect<=0) Damage(i,-Mathf.Sign(p.x));
            }
            return;
        }
        for(int j=0;j<floorVents.Length;j++) {
            var r=floorVents[j];
            r.enabled=show;
            if(!show) continue;
            float x=j-10.5f;
            float pulse=.5f+.5f*Mathf.Sin(t*15+j*.63f);
            r.sprite=!live?prism:Cathedral?fissure:Grove?thorns:halo;
            r.color=Color.Lerp(Ink(Cathedral?"FF321C":Grove?"65C492":"B5F025"),Ink("FFF3A0"),pulse*.57f);
            float y=live?height*.5f:.14f+.12f*pulse;
            r.transform.position=new Vector2(x,y);
            r.transform.localScale=live?new Vector3(Cathedral?5:Grove?.72f:2.5f,height*(Grove?1:1.55f),1):new Vector3(.72f,.2f+.12f*pulse,1);
        }
    }
}
