using UnityEngine;

public partial class KnotGame
{
    readonly SpriteRenderer[] aura=new SpriteRenderer[2];
    SpriteRenderer echo;
    void Activate(int i,int slot,InputFrame input,ref Vector2 v)
    {
        int hero=Hero(i);
        var direction=input.aim.sqrMagnitude>.1f ? input.aim.normalized : new Vector2(facing[i],0);
        if(hero==1 && slot==3) {
            s.StartRage();
            Tone(.64f);
            return;
        }
        if(hero==2 && slot==2) {
            s.wingOwner=i;
            s.wingLeft=HeroStats.WingJump+HeroStats.GlideSeconds;
            jump[i]=grace[i]=0;
            v.y=tuning.jump*HeroStats.For(hero).jumpFactor;
            Tone(1.78f);
            return;
        }
        if(hero==1 && slot==1) {
            s.BottleStrike(bodies[i].position,facing[i]);
            Tone(s.bottleHit?1.94f:.82f);
            BossHit(hero,slot);
            return;
        }
        s.flash[i]=.36f;
        Tone(.8f+.22f*slot+.08f*hero);
        if(slot==0 || slot==(hero==1?2:3)) {
            CastArt(i,hero,slot!=0,direction);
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


            case 9: // Estela
                s.freeze=2; s.clearMist=4; s.flash[i]=HeroStats.DashSeconds;
                v.x=HeroStats.DashVelocity(input.move.x,facing[i]);
                coast[i]=0;
                iceBurst[i]=v.x;
                dash[i]=HeroStats.DashSeconds;
                break;

        }
        BossHit(hero,slot);
    }
    void Effects(float dt)
    {
        bool charging=s.WindingUp;
        s.TickWings(dt);
        s.TickRage(dt);
        if(charging && s.Enraged(1)) Tone(1.92f);
        s.mirror=Mathf.Max(0,s.mirror-dt);
        s.reflect=Mathf.Max(0,s.reflect-dt);
        s.clearMist=Mathf.Max(0,s.clearMist-dt);
        if(s.phase!=3 && s.phase!=4) s.echo=Mathf.Max(0,s.echo-dt);
        for(int i=0;i<party;i++) s.flash[i]=s.flash[i]<=dt+.00001f?0:s.flash[i]-dt;
    }
    void RenderEffects()
    {
        for(int i=0;i<party;i++) {
            aura[i].transform.position=bodies[i].position;
            DrawShell(i);
            bool rage=s.Enraged(Hero(i));
            aura[i].enabled=rage || s.flash[i]>0 && !shells[i].enabled;
            aura[i].color=rage?Ink("FF263E"):Ink(i==0?"FFC271":"7EECFF");
            aura[i].transform.localScale=Vector3.one*(rage?3.7f+.3f*Mathf.Sin(s.time*16):3);
        }
        echo.enabled=s.echo>0;
        echo.transform.position=s.attached?RailPosition+Vector2.up*.7f:s.portal;
        if(mist) mist.enabled=s.clearMist<=0;
    }
}
