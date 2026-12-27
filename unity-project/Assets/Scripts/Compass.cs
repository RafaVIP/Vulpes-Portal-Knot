using UnityEngine;
using UnityEngine.InputSystem;

public partial class KnotGame
{
    static readonly string[] tips={
        "Gira y golpea con la cola a todos los enemigos cercanos.",
        "Apunta en horizontal o vertical. Dos portales a 6 m, sin daño. Recarga de 2 s tras el segundo.",
        "Devuelve proyectiles y protege al dúo durante 1,4 s.",
        "Carga un rayo hasta el borde de la pantalla en la dirección elegida.",
        "Desenvaina una espada de bambú y corta hacia delante.",
        "Cada baja carga el tónico. Consume todas las cargas para curar ½ corazón por carga y saltar más alto 3 s.",
        "Atrae a los enemigos cercanos por ambos lados y golpéalos al girar.",
        "Furia 5 s, +2 s por baja, +0,5 daño y dos escudos rojos. Cada dos bajas normales otorgan un escudo de jade.",
        "Lanza un bloque de hielo en la dirección elegida.",
        $"Dash de 3 m cada {HeroStats.DashCooldown:0.0} s. Cruza sin hacer ni recibir daño.",
        "Actívalo en el aire para saltar otra vez y volar 1 s. Dirige con el movimiento. Recarga de 4 s.",
        "Lanza un muñeco de nieve y congela el mapa durante 2 segundos."
    };
    static readonly int[] unlock={1,3,6,8};
    // Rows 0–2 contain four skills per hero. Row 3 holds health, shield and map art.
    readonly Sprite[] hudIcons=new Sprite[16];
    Texture2D radarGlass;
    void LoadHudArt()
    {
        var atlas=Resources.Load<Texture2D>("HudIcons");
        int cell=atlas.width/4;
        for(int i=0;i<hudIcons.Length;i++)
            hudIcons[i]=Sprite.Create(atlas,new Rect(i%4*cell,(3-i/4)*cell,cell,cell),
                Vector2.one*.5f,cell,0,SpriteMeshType.FullRect);
        heart=hudIcons[12];
        hudDisc=Effect(256,256,(x,y)=>{
            float d=new Vector2(x-127.5f,y-127.5f).magnitude;
            return new Color(1,1,1,Mathf.Clamp01(128-d));
        }).texture;
        hudGem=Effect(96,96,(x,y)=>new Color(1,1,1,
            Mathf.Clamp01(48-Mathf.Abs(x-47.5f)-Mathf.Abs(y-47.5f)))).texture;
        radarGlass=Effect(512,512,(x,y)=>{
            var p=new Vector2(x-255.5f,y-255.5f);
            float r=p.magnitude;
            if(r>255) return Color.clear;
            float a=Mathf.Atan2(p.y,p.x);
            float tick=Mathf.Abs(Mathf.Sin(a*24))*r/24;
            float edge=Mathf.Clamp01(2.4f-Mathf.Abs(r-252));
            if(r>239 && r<248 && tick<1.45f) edge=.67f;
            if(r>232 && Mathf.Abs(Mathf.Sin(a*2))*r<4) edge=.95f;
            if(edge>0) return new Color(1,.85f,.59f,.92f*edge);
            float ring=Mathf.Abs(r-155);
            float line=Mathf.Min(Mathf.Abs(p.x),Mathf.Abs(p.y));
            if(r<230 && (ring<1 || line<.95f)) return new Color(.63f,.77f,1,.16f);
            return new Color(.045f,.038f,.13f,.35f+.24f*r*r/(255*255));
        }).texture;
    }
    void Sigil(Rect r,int hero,int k)
    {
        Stamp(hudIcons[hero*4+k],r.center.x,r.center.y,r.width,r.height);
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
        float left=hero==0?.38f:hero==1?.39f:.28f;
        GUI.DrawTextureWithTexCoords(new Rect(p.x-27,p.y-28,54,51),cast[hero].texture,new Rect(left,.55f,.46f,.45f));
        for(int k=0;k<4;k++) {
            Vector2 q=p+compass[k]*60;
            if(k>=Slots) { Jewel(q.x,q.y,8,"9987A9"); continue; }
            float cd=hero==0 && k==1?s.portalDelay:s.cooldown[4*i+k];
            if(hero==1 && k==3) cd=Mathf.Max(cd,s.rageDelay);
            Box(new Rect(q.x-22,q.y-22,44,44),cd>0?"796487":Gold,1,22);
            Box(new Rect(q.x-20,q.y-20,40,40),InkBlue,1,20);
            if(cd>0) TextAt(new Rect(q.x-20,q.y-18,40,33),(Mathf.Ceil(cd*10)/10).ToString("0.0"),13,tint,true);
            else Sigil(new Rect(q.x-15,q.y-15,30,30),hero,k);
            var badge=new Rect(q.x+8,q.y+8,20,20);
            Box(badge,tint,1,10);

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
        Vector2 focus=transform.position;
        Vector2 Point(Vector2 v)=>center+Vector2.Scale(v-focus,new Vector2(scale,-scale));
        // Sample the same survey as the large chart, clipped to the brass bezel.
        if(survey && plan!=null && Event.current.type==EventType.Repaint){
            var origin=Point(plan.Local(0,plan.h));
            float width=plan.w*scale,height=plan.h*scale;
            for(int y=-58;y<58;y+=4){
                float span=Mathf.Sqrt(inner*inner-(y+2)*(y+2));
                float x=Mathf.Max(origin.x,center.x-span);
                float top=Mathf.Max(origin.y,center.y+y);
                float w=Mathf.Min(origin.x+width,center.x+span)-x;
                float h=Mathf.Min(origin.y+height,center.y+y+4)-top;
                if(w>0 && h>0) GUI.DrawTextureWithTexCoords(new Rect(x,top,w,h),survey,
                    new Rect((x-origin.x)/width,1-(top+h-origin.y)/height,w/width,h/height));
            }
        }
        GUI.DrawTexture(r,radarGlass);
        if(plan!=null) for(int j=0;j<plan.gates.Length;j++){
            var g=plan.gates[j];
            if(Broken(j)) continue;
            var p=Point(plan.Local(g.x,g.y));
            var q=Point(plan.Local(g.x,g.y+g.h));
            if((p-center).magnitude>inner-6 || (q-center).magnitude>inner-6) continue;
            Box(new Rect(p.x-1,q.y,2,p.y-q.y),g.kind=="G"?"66FFAC":g.kind=="D"?"70DCFF":"BE86FF",.87f);
            if(g.kind=="F"){ChartPortal(q,7);ChartPortal(p,7);}
        }
        void Dot(Vector2 v,string color,float size) {
            var p=Point(v);
            if(Vector2.Distance(p,center)>inner-size) return;
            Jewel(p.x,p.y,size+2,InkBlue); Jewel(p.x,p.y,size,color);
        }
        foreach(var f in surfaces) {
            var p=Point(f.root.position);
            if(f.kind=="r"){
                float width=f.width*scale;
                for(int i=0;i<Mathf.CeilToInt(width);i++){
                    var dot=p+new Vector2(i-width*.5f,5*scale*(i/width-.5f));
                    if((dot-center).sqrMagnitude<(inner-2)*(inner-2))
                        Box(new Rect(dot.x-1,dot.y-1,2,2),palettes[s.levelId-1]);
                }
                continue;
            }
            // Clip each platform to the circle at its own height.
            float dy=Mathf.Abs(p.y-center.y)+2;
            if(dy>=inner) continue;
            float span=Mathf.Sqrt(inner*inner-dy*dy);
            float half=f.width*scale*.5f;
            float from=Mathf.Max(center.x-span,p.x-half);
            float to=Mathf.Min(center.x+span,p.x+half);
            if(to-from<.5f) continue;
            Box(new Rect(from-.4f,p.y-1.45f,to-from+.8f,3.1f),InkBlue,.85f,1.5f);
            Box(new Rect(from,p.y-1,to-from,2),palettes[s.levelId-1],f.solid.enabled?1:.32f,1);
        }
        if(s.bonus<=0) {
            for(int j=0;j<relics.Length;j++) if(relics[j].enabled) {
                var p=Point(HeartPosition(j));
                if(Vector2.Distance(p,center)<inner-5)
                    Stamp(heart,p.x,p.y,9,9);
            }
            foreach(var f in s.foes) if(f.hp>0) Dot(f.pos,"FF658A",4);
            for(int j=0;j<Count(Rules.Mask(s.levelId));j++) if((s.nodes&(1<<j))==0) Dot(targets[j],Gold,5);
            foreach(var spike in traps) Dot(spike.transform.position,"F28455",3);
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

    }
}
