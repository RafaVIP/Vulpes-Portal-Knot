using UnityEngine;

public partial class KnotGame
{
    SpriteRenderer shield,rail;
    Vector2 RailPosition => new Vector2(Mathf.Sin(s.railTime)*2,2.7f);
    void SetPieces()
    {
        if(s.bonus>0 || s.arena) return;
        if(plan==null && (s.levelId==3 || s.levelId==4 || s.levelId==7 || s.levelId==10)) {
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
            shield=Shape("Escudo",targets[0]+Vector2.up,.8f,.8f,"FFFFFF",3);
            shield.sprite=hudIcons[14];
        }
    }
    void DrawEncounter()
    {
        if(rail) rail.transform.position=RailPosition-Vector2.up*.19f;
        if(shield) shield.enabled=!s.collected;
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
    }
}
