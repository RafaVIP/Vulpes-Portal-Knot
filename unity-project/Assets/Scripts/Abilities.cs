using UnityEngine;

public partial class KnotGame
{
    readonly SpriteRenderer[] aura=new SpriteRenderer[2];
    SpriteRenderer echo;
    void Activate(int i,int slot,InputFrame input,ref Vector2 v)
    {
        int hero=Hero(i);
        var direction=input.aim.sqrMagnitude>.1f ? input.aim.normalized : new Vector2(facing[i],0);
        s.flash[i]=.36f;
        Tone(.8f+.22f*slot+.08f*hero);
        if(slot==0 || slot==3) {
            CastArt(i,hero,slot==3,direction);
            BossHit(hero,slot);
            return;
        }
        switch(hero*4+slot) {

            case 1: // Portales gemelos
                Shoot(i,s.sight);
                break;
            case 2: // Espejo
                s.mirror=s.reflect=1.4f; s.flash[i]=1.4f;
                break;


            case 5: // Slam
                v.y=-14; s.freeze=2; s.slam=true;
                break;
            case 6: // Pulso
                s.freeze=3; s.clearMist=3; s.reflect=1; s.flash[i]=1;
                break;


            case 9: // Estela
                s.freeze=2; s.clearMist=4; s.flash[i]=1;
                v.x=HeroStats.DashVelocity(input.move.x,facing[i]);
                iceBurst[i]=v.x;
                dash[i]=HeroStats.DashSeconds;
                break;
            case 10: // Rebote
                iceBurst[i]=0;
                v=new Vector2(-facing[i]*9,tuning.jump); dash[i]=.28f; s.reflect=.8f;
                break;

        }
        BossHit(hero,slot);
    }
    void Effects(float dt)
    {
        s.mirror=Mathf.Max(0,s.mirror-dt);
        s.reflect=Mathf.Max(0,s.reflect-dt);
        s.clearMist=Mathf.Max(0,s.clearMist-dt);
        if(s.phase!=3 && s.phase!=4) s.echo=Mathf.Max(0,s.echo-dt);
        for(int i=0;i<party;i++) s.flash[i]=Mathf.Max(0,s.flash[i]-dt);
    }
    void RenderEffects()
    {
        for(int i=0;i<party;i++) {
            aura[i].transform.position=bodies[i].position;
            DrawShell(i);
            aura[i].enabled=s.flash[i]>0 && !shells[i].enabled;
        }
        echo.enabled=s.echo>0;
        echo.transform.position=s.attached?RailPosition+Vector2.up*.7f:s.portal;
        if(mist) mist.enabled=s.clearMist<=0;
    }
}
