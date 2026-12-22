using UnityEngine;

public partial class KnotGame
{
    SpriteRenderer boss,orb,shield,rail,watcher;
    Vector2 RailPosition => new Vector2(Mathf.Sin(s.railTime)*2,2.7f);
    Vector2 WatcherPosition => new Vector2(4.3f+Mathf.Sin(s.foeTime)*2.2f,2.1f+.42f*Mathf.Sin(3*s.foeTime));
    Vector2 Source => boss ? new Vector2(exit,3.85f+Mathf.Sin(s.time)*.35f) : WatcherPosition;
    bool Combat => s.bonus==0 && !s.campaignComplete && (s.levelId==10
        ? s.phase!=0 && s.phase!=3 && s.phase!=5 : s.levelId>=2 && s.stun<=0);
    void SetPieces()
    {
        watcher=null;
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
        if(s.levelId<2) return;
        orb=Shape("Orbe",default,1.35f,1.35f,"FF6933",4);
        orb.sprite=halo;
        if(s.levelId!=10) {
            watcher=Shape("Vigía",WatcherPosition,1.4f,1.4f,"FF7589",3);
            watcher.sprite=arch;
            return;
        }
        for(int i=0;i<4;i++) Decorate("Pilar",new Vector2(-6+5*i,0),3.6f,shrine,-2);
        boss=Shape("Messifer",Source,3.6f,3.6f,"FFFFFF",2);
        boss.sprite=messifer;
    }
    void DrawEncounter()
    {
        if(rail) rail.transform.position=RailPosition-Vector2.up*.19f;
        if(shield) shield.enabled=!s.collected;
        if(boss) { boss.enabled=!s.campaignComplete; boss.transform.position=Source; }
        if(watcher) {
            watcher.transform.position=WatcherPosition;
            watcher.enabled=s.stun<=0;
            watcher.color=Ink(s.freeze>0?"65EDFF":"FF7589");
        }
        if(orb) {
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
            if(watcher && s.flash[i]>0 && Vector2.Distance(s.position[i],WatcherPosition)<1.6f)
                s.stun=3;
        }
        if(!Combat) { s.projectileLife=0; return; }
        if(s.projectileLife<=0) {
            s.returning=false;
            s.bolt=Source;
            s.boltVelocity=(s.position[(int)s.time%party]-s.bolt).normalized*(boss?4:2.4f);
            s.projectileLife=4;
        }
        s.projectileLife-=dt;
        if(s.returning) {
            s.bolt=Vector2.MoveTowards(s.bolt,Source,dt*10);
            if(Vector2.Distance(s.bolt,Source)<.3f) {
                s.projectileLife=0; s.stun=3; s.integrity=Mathf.Min(100,s.integrity+8); Tone(1.8f);
            }
            return;
        }
        s.bolt+=s.boltVelocity*dt*(s.freeze>0?.15f:1);
        for(int i=0;i<party;i++) {
            if(Vector2.Distance(s.position[i],s.bolt)>(s.reflect>0?2.2f:.66f)) continue;
            if(s.reflect>0) { s.returning=true; s.projectileLife=3; return; }
            s.projectileLife=0;
            if(s.flash[i]<=0 && s.time>hurt) {
                if(s.shield) s.shield=false;
                else s.integrity-=boss?14:6;
                hurt=s.time+1;
            }
            break;
        }
    }
}
