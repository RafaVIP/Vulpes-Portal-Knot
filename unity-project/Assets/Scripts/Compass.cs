using UnityEngine;
using UnityEngine.InputSystem;

public partial class KnotGame
{
    static readonly string[] tips={
        "Gira y golpea con la cola a todos los enemigos cercanos.",
        "Coloca ambos portales seguidos. Recarga de 2 s desde el segundo. Cruza por cualquiera.",
        "Devuelve proyectiles y protege al dúo durante 1,4 s.",
        "Concentra energía entre las patas y extiende los brazos para disparar un rayo de 12 m.",
        "Desenvaina una espada de bambú y corta hacia delante.",
        "Rompe una botella sobre un enemigo cercano. Aturde 1 s sin hacer daño. Recarga de 3 s.",
        "Gira y golpea a todos los enemigos a tu alrededor.",
        "5 s de furia y +2 s por baja propia. +50 % de velocidad, daño doble e inmunidad a golpes.",
        "Lanza un bloque de hielo en la dirección elegida.",
        $"Dash de 3 m cada {HeroStats.DashCooldown:0.0} s. Cruza sin hacer ni recibir daño. Ralentiza y disipa bruma.",
        "Actívalo en el aire para saltar otra vez y volar 1 s. Dirige con el movimiento. Recarga de 4 s.",
        "Lanza un muñeco de nieve y congela el mapa durante 1 segundo."
    };
    static readonly int[] unlock={1,3,6,8};
    Texture2D sigils;
    void Sigil(Rect r,int hero,int k)
    {
        if(hero==0 && k==1) {
            for(int j=0;j<2;j++) {
                float cx=r.x+r.width*(j==0?.27f:.73f);
                GUI.color=Ink(j==0?"62FAFF":"FF9858");
                Stamp(arch,cx,r.center.y,r.width*.42f,r.height*.85f,0);
                GUI.color=Color.white;
                Stamp(whirl,cx,r.center.y,r.width*.28f,r.height*.54f);
            }
            return;
        }
        if(hero==1 && k==1) {
            Bottle(r.center,r.height*.93f,32);
            return;
        }
        if(hero==1 && k==3) {
            var old=GUI.color;
            GUI.color=Ink("FF554B");
            GUI.DrawTextureWithTexCoords(r,rageFrames[3].texture,new Rect(.64f,.215f,.285f,.28f));
            GUI.color=old;
            return;
        }
        if(hero==2 && k==2) {
            Stamp(poses[2,7],r.center.x,r.center.y,r.width,r.height);
            return;
        }
        if(hero==2 && k==3) { GUI.DrawTexture(r,snowMascot.texture); return; }
        if(k==0 || k==3 || hero==1 && k==2) {
            int column=hero;
            float y=k==0?.5f:0;
            GUI.DrawTextureWithTexCoords(r,spells,new Rect(column*.25f,y,.25f,.5f));
            return;
        }
        if(!sigils) sigils=Resources.Load<Texture2D>("Sigils");
        GUI.DrawTextureWithTexCoords(r,sigils,new Rect(k*.25f,(3-hero)*.25f,.25f,.25f));
    }
    void Guide(float x,float y)
    {
        int hover=-1;
        for(int k=0;k<4;k++) {
            var r=new Rect(x-98+k*52,y-20,40,40);
            bool hot=r.Contains(Event.current.mousePosition);
            if(hot || PointedSkill()==k) hover=k;
            if(GUI.Button(r,GUIContent.none,GUIStyle.none)) Preview(k);
            if(Previewing && previewSlot==k) hot=true;
            Box(r,hot?Gold:accents[portrait],1,20);
            Box(new Rect(r.x+2,r.y+2,36,36),hot?"68446A":InkBlue,1,18);
            Sigil(new Rect(r.x+5,r.y+5,30,30),portrait,k);
        }
        if(Previewing) {
            TextAt(new Rect(x-170,y+21,340,23),names[portrait,previewSlot],14,Gold,true,true);
            return;
        }
        if(hover<0) {
            TextAt(new Rect(x-170,y+22,340,22),usingPad?"Stick derecho + A   Probar habilidad":"Pasa el cursor para leer   ·   Clic para probar",12,Lilac,true);
            return;
        }
        Box(new Rect(x-161,y-123,322,97),InkBlue,.98f,15);
        TextAt(new Rect(x-150,y-119,300,34),names[portrait,hover]+"   ·   N"+unlock[hover],18,Gold,true,true);
        TextAt(new Rect(x-143,y-85,286,49),tips[portrait*4+hover],13,Cream,true);
    }
    static readonly Vector2[] compass={Vector2.right,Vector2.down,Vector2.left,Vector2.up};
    void Wheel(int i)
    {
        int hero=Hero(i);
        var p=new Vector2(i==0?WheelInset:uiWidth-WheelInset,uiHeight-WheelOffset);
        string tint=s.Enraged(hero)?"FF596A":accents[hero];
        if(s.Enraged(hero)) {
            if(s.bonusNotice>0) {
                float top=p.y-163+12*s.bonusNotice/GameState.BonusNotice;
                var badge=new Rect(p.x-34,top,68,28);
                Box(badge,"FFCF77",1,14);
                TextAt(badge,$"+{GameState.RageBonus:0} s",17,InkBlue,true,true);
            }
            Box(new Rect(p.x-76,p.y-119,152,28),"8C1536",.96f,14);
            TextAt(new Rect(p.x-76,p.y-119,152,28),$"BERSERKER  {Mathf.Ceil(s.rageLeft*10)/10:0.0} s",13,Cream,true);
        }
        Box(new Rect(p.x-63,p.y-63,126,126),InkBlue,.65f,63);
        GUI.DrawTexture(new Rect(p.x-61,p.y-61,122,122),orbit);
        Box(new Rect(p.x-36,p.y-36,72,72),tint,1,36);
        Box(new Rect(p.x-34,p.y-34,68,68),InkBlue,1,34);
        float left=hero==0?.49f:hero==1?.39f:.28f;
        GUI.DrawTextureWithTexCoords(new Rect(p.x-27,p.y-28,54,51),cast[hero].texture,new Rect(left,.55f,.46f,.45f));
        for(int k=0;k<4;k++) {
            Vector2 q=p+compass[k]*60;
            if(k>=Slots) { Jewel(q.x,q.y,8,"9987A9"); continue; }
            float cd=hero==0 && k==1?s.portalDelay:s.cooldown[4*i+k];
            Box(new Rect(q.x-22,q.y-22,44,44),cd>0?"796487":Gold,1,22);
            Box(new Rect(q.x-20,q.y-20,40,40),InkBlue,1,20);
            if(cd>0) TextAt(new Rect(q.x-20,q.y-18,40,33),(Mathf.Ceil(cd*10)/10).ToString("0.0"),13,tint,true);
            else Sigil(new Rect(q.x-15,q.y-15,30,30),hero,k);
            var badge=new Rect(q.x+8,q.y+8,20,20);
            Box(badge,tint,1,10);
            if(!sigils) sigils=Resources.Load<Texture2D>("Sigils");
            if(pads[PadIndex(i)].connected && (!online || i==(host?0:1))) TextAt(badge,XboxButton(online?0:i,k),11,InkBlue,true);
            else {
                string label=KeyLabel((online?0:i)*PlayerStride+k,true);
                if(label.Length>2) badge=new Rect(q.x+2,q.y+8,32,20);
                Box(badge,tint,1,10);
                TextAt(badge,label,label.Length>2?9:12,InkBlue,true);
            }
        }
    }
    void Radar()
    {
        const float radius=62, scale=3.6f, inner=radius-4;
        var center=new Vector2(uiWidth-82,121);
        var r=new Rect(center.x-radius,center.y-radius,radius*2,radius*2);
        Box(r,InkBlue,.58f,radius);
        GUI.DrawTexture(r,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,
            new Color(1,.87f,.65f,.6f),1,radius);
        Vector2 focus=transform.position;
        Vector2 Point(Vector2 v)=>center+Vector2.Scale(v-focus,new Vector2(scale,-scale));
        void Dot(Vector2 v,string color,float size) {
            var p=Point(v);
            if(Vector2.Distance(p,center)>inner-size) return;
            Jewel(p.x,p.y,size+2,InkBlue); Jewel(p.x,p.y,size,color);
        }
        foreach(var f in surfaces) {
            var p=Point(f.root.position);
            // Clip each platform to the circle at its own height.
            float dy=Mathf.Abs(p.y-center.y)+2;
            if(dy>=inner) continue;
            float span=Mathf.Sqrt(inner*inner-dy*dy);
            float half=f.width*scale*.5f;
            float from=Mathf.Max(center.x-span,p.x-half);
            float to=Mathf.Min(center.x+span,p.x+half);
            if(to>from) Box(new Rect(from,p.y-1,to-from,2),palettes[s.levelId-1],f.solid.enabled?.9f:.3f,1);
        }
        if(s.bonus<=0) {
            for(int j=0;j<relics.Length;j++) if(relics[j].enabled) {
                var p=Point(HeartPosition(j));
                if(Vector2.Distance(p,center)<inner-5)
                    GUI.DrawTexture(new Rect(p.x-4,p.y-4,8,8),heart.texture);
            }
            foreach(var f in s.foes) if(f.hp>0) Dot(f.pos,"FF658A",3);
            for(int j=0;j<Count(Rules.Mask(s.levelId));j++) if((s.nodes&(1<<j))==0) Dot(targets[j],Gold,5);
            foreach(var spike in traps) Dot(spike.transform.position,"F28455",2);
        }
        Dot(gate.transform.position,Full?"3BFFDF":"97899C",6);
        for(int i=0;i<party;i++) {
            var p=center+Vector2.ClampMagnitude(Point(s.position[i])-center,inner-7);
            float pulse=6+Mathf.Sin(s.time*5);
            string c=i==0?"FFFFFF":"D197FF";
            Box(new Rect(p.x-pulse,p.y-pulse,2*pulse,2*pulse),c,.42f,pulse);
            Box(new Rect(p.x-5,p.y-5,10,10),InkBlue,1,5);
            Box(new Rect(p.x-3.5f,p.y-3.5f,7,7),c,1,4);
        }
        var e=Event.current;
        if(e.type==EventType.MouseDown && e.button==0 && Vector2.Distance(e.mousePosition,center)<=radius) {
            e.Use();
            ToggleChart();
        }
    }
}
