using UnityEngine;

public partial class KnotGame
{
    Threat bossReturn;
    SpriteRenderer boss,orb,shield,rail;
    Vector2 RailPosition => new Vector2(Mathf.Sin(s.railTime)*2,2.7f);
    Vector2 Source => new Vector2(exit,finishHeight+3.85f+Mathf.Sin(s.weatherTime)*.35f);
    bool Combat => s.bonus==0 && !s.campaignComplete && s.levelId==10 &&
        s.phase!=0 && s.phase!=3 && s.phase!=5 && s.stun<=0;
    void SetPieces()
    {
        if(s.bonus>0) return;
        if(s.levelId==3 || s.levelId==4 || s.levelId==7 || s.levelId==10) {
            rail=Shape("Riel",RailPosition,1,1,"CEB3FF",2);
            rail.sprite=island;
            rail.transform.localScale=Vector3.one*(2/island.bounds.size.x);
            rail.gameObject.layer=Ground;
            var surface=rail.gameObject.AddComponent<BoxCollider2D>();
            surface.size=new Vector2(island.bounds.size.x,.22f);
            surface.offset=new Vector2(0,.29f);
            surface.usedByEffector=true;
            rail.gameObject.AddComponent<PlatformEffector2D>().useOneWay=true;
            rail.gameObject.AddComponent<Rigidbody2D>().bodyType=RigidbodyType2D.Kinematic;
        }
        if(s.levelId==2 || s.levelId==10) {
            shield=Shape("Escudo",targets[0]+Vector2.up,.8f,.8f,"74FFFF",3);
            shield.sprite=arch;
        }
        if(s.levelId!=10) return;
        orb=Shape("Orbe",default,1.35f,1.35f,"FF6933",4);
        orb.sprite=halo;
        bossReturn=new Threat{shot=orb,aim=Shape("Rebote",default,1,1,"FFFFFF",8)};
        for(int k=0;k<bossReturn.trail.Length;k++) bossReturn.trail[k]=Shape("Estela espejo",default,1,1,"FFFFFF",7);
        for(int i=0;i<4;i++) Decorate("Pilar",new Vector2(exit-6+4*i,finishHeight),3.6f,shrine,-2);
        boss=Shape("Messifer",Source,3.6f,3.6f,"FFFFFF",2);
        boss.sprite=messifer;
    }
    void DrawEncounter()
    {
        if(rail) rail.transform.position=RailPosition-Vector2.up*.19f;
        if(shield) shield.enabled=!s.collected;
        if(boss) { boss.enabled=!s.campaignComplete; boss.transform.position=Source; }
        if(orb) {
            float age=3-s.stun;
            if(s.returning && !s.campaignComplete && (Combat && s.projectileLife>0 || age<.4f)) {
                float u=1-Vector2.Distance(s.bolt,Source)/Mathf.Max(.01f,Vector2.Distance(s.returnOrigin,Source));
                DrawReturn(bossReturn,s.returnOrigin,Source,s.bolt,Mathf.Clamp01(u),age<.4f?age:-1);
                return;
            }
            bossReturn.aim.enabled=false;
            foreach(var part in bossReturn.trail) part.enabled=false;
            orb.sprite=halo;
            orb.transform.localScale=Vector3.one*1.35f;
            orb.enabled=Combat && s.projectileLife>0;
            orb.transform.position=s.bolt;
            orb.color=Ink(s.returning?"74FBE6":"FF7744");
        }
    }
    void Encounter(float dt)
    {
        if(s.bonus>0) return;
        if(s.freeze>0) s.freeze-=dt;
        else if(s.phase!=3 && s.phase!=5) { s.railTime+=dt; s.foeTime+=dt; }
        s.stun=Mathf.Max(0,s.stun-dt);
        for(int i=0;i<party;i++) {
            if(shield && !s.collected && Vector2.Distance(s.position[i],shield.transform.position)<1)
                s.shield=s.collected=true;
        }
        if(s.phase==0) Fight(dt);
        if(!Combat) { s.projectileLife=0; return; }
        if(s.projectileLife<=0) {
            s.returning=false;
            s.bolt=Source;
            s.boltVelocity=(s.position[(int)s.time%party]-s.bolt).normalized*(3.5f+s.phase*.3f);
            s.projectileLife=4;
        }
        s.projectileLife-=dt;
        if(s.returning) {
            s.bolt=Vector2.MoveTowards(s.bolt,Source,dt*10);
            if(Vector2.Distance(s.bolt,Source)<.3f) {
                if(s.phase==6) {
                    s.campaignComplete=true;
                    safe=new SavePoint(s);
                }
                s.projectileLife=0; s.stun=3; s.integrity=Mathf.Min(100,s.integrity+8); Tone(1.8f);
            }
            return;
        }
        s.bolt+=s.boltVelocity*dt*(s.freeze>0?.15f:1);
        for(int i=0;i<party;i++) {
            if(IceDashing(i)) continue;
            if(Vector2.Distance(s.position[i],s.bolt)>(s.reflect>0?2.2f:.66f)) continue;
            if(s.reflect>0) {
                if(s.phase==6 && (s.mirror<=0 || !solo && Vector2.Distance(s.position[0],s.position[1])<8)) {
                    s.projectileLife=0;
                    return;
                }
                s.returnOrigin=s.bolt; Tone(1.46f); s.returning=true; s.projectileLife=3; return; }
            s.projectileLife=0;
            HitPlayer(i,1,EnemyDamage(s.levelId));
            break;
        }
    }
}
