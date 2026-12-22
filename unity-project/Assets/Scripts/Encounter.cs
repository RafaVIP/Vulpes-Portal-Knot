using UnityEngine;

public partial class KnotGame
{
    SpriteRenderer boss,orb,shield,rail;
    Vector2 OrbPosition => new Vector2(exit+1-Mathf.Repeat(s.time*3,21),1.25f+Mathf.Sin(s.time*3)*.6f);
    Vector2 RailPosition => new Vector2(Mathf.Sin(s.railTime)*2,2.7f);

    void SetPieces()
    {
        if(s.bonus>0) return;
        if(s.levelId>=3) {
            rail=Shape("Riel",RailPosition,2,.24f,"B48CFF",2);
            rail.gameObject.layer=Ground;
            rail.gameObject.AddComponent<BoxCollider2D>();
            rail.gameObject.AddComponent<Rigidbody2D>().bodyType=RigidbodyType2D.Kinematic;
        }
        if(s.levelId==2 || s.levelId==10)
            shield=Shape("Escudo",new Vector2(-5,3),.5f,.5f,"74FFFF",3);
        if(s.levelId!=10) return;
        for(int i=0;i<4;i++)
            Shape("Pilar",new Vector2(-6+5*i,2),.45f,4,"674689",-1);
        boss=Shape("Messifer",new Vector2(exit,4),2,2,"CA3E77",2);
        boss.transform.rotation=Quaternion.Euler(0,0,45);
        Shape("Núcleo",new Vector2(exit,4),.5f,.5f,"FFDA93",3);
        orb=Shape("Orbe",OrbPosition,.45f,.45f,"FF8051",4);
    }
    void DrawEncounter()
    {
        if(rail) rail.transform.position=RailPosition;
        if(shield) shield.enabled=!s.collected;
        if(!boss) return;
        boss.enabled=!s.campaignComplete;
        orb.enabled=s.phase>0 && s.phase!=3 && s.phase!=5 && !s.campaignComplete;
        orb.transform.position=OrbPosition;
    }
    void Encounter(float dt)
    {
        if(s.bonus>0) return;
        if(s.freeze>0) s.freeze-=dt;
        else if(s.phase!=3 && s.phase!=5) s.railTime+=dt;
        for(int i=0;i<2;i++) {
            if(shield && !s.collected && Vector2.Distance(s.position[i],shield.transform.position)<1) {
                s.shield=s.collected=true;
            }
            if(s.phase==0 || s.phase==3 || s.phase==5 || s.campaignComplete) continue;
            if(s.time>hurt && Vector2.Distance(s.position[i],OrbPosition)<.75f) {
                if(s.shield) s.shield=false;
                else s.integrity-=14;
                hurt=s.time+1;
            }
        }
    }
}
