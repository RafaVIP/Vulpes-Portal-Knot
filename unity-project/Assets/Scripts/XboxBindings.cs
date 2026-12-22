using UnityEngine;
using UnityEngine.InputSystem;

public partial class KnotGame
{
    const int PadPortal=6,PadFlight=7,PadMap=8;
    static readonly string[] padNames={"A","B","X","Y","LB","RB","LT","RT","Vista"};
    static readonly string[] padActions={"Habilidad 1","Habilidad 2","Habilidad 3","Habilidad 4","Saltar","Altar","Portal","Vuelo libre","Mapa"};
    readonly int[][] layouts={DefaultXbox(true),DefaultXbox(true)};
    int padSlot=-1,padPlayer;
    string padNote="";
    Texture2D padImage;

    public static int[] DefaultXbox(bool jumpOnA) => jumpOnA?
        new[]{East,North,West,R1,South,L1,R2,L2,Select}:
        new[]{South,East,North,West,R1,L1,R2,L2,Select};
    public static int XboxActions(int held,int[] layout,bool fox)
    {
        int actions=0;
        for(int j=0;j<6;j++) if((held&layout[j])!=0) actions|=1<<j;
        if(fox && (held&layout[PadPortal])!=0) actions|=64;
        return actions;
    }
    public static int XboxActions(int held,bool jumpOnA,bool fox) => XboxActions(held,DefaultXbox(jumpOnA),fox);
    string XboxButton(int player,int slot) => padNames[System.Array.IndexOf(padBits,layouts[player][slot])];
    static readonly int[] padBits={South,East,West,North,L1,R1,L2,R2,Select};
    void LoadXbox()
    {
        padImage=Resources.Load<Texture2D>("XboxGuide");
        for(int i=0;i<2;i++) {
            layouts[i]=DefaultXbox(PlayerPrefs.GetInt("xbox.jumpA."+i,1)!=0);
            for(int j=0;j<padBits.Length;j++) {
                int value=PlayerPrefs.GetInt($"xbox.bind.{i}.{j}",layouts[i][j]);
                if(System.Array.IndexOf(padBits,value)>=0) AssignBinding(layouts[i],j,value);
            }
        }
    }
    void SaveXbox(int i)
    {
        for(int j=0;j<padBits.Length;j++) PlayerPrefs.SetInt($"xbox.bind.{i}.{j}",layouts[i][j]);
        PlayerPrefs.Save();
    }
    bool MapPressed()
    {
        if(solo || online) return pads[PadIndex(0)].Tap(layouts[0][PadMap]);
        return pads[PadIndex(0)].Tap(layouts[0][PadMap]) || pads[PadIndex(1)].Tap(layouts[1][PadMap]);
    }
    void SetPadButton(int bit)
    {
        int other=AssignBinding(layouts[padPlayer],padSlot,bit);
        padNote="P"+(padPlayer+1)+"   ·   "+PadLabel(padSlot)+"   "+XboxButton(padPlayer,padSlot);
        if(other!=padSlot) padNote+="      /      "+PadLabel(other)+"   "+XboxButton(padPlayer,other);
        SaveXbox(padPlayer);
        padSlot=-1;
    }
    string PadLabel(int slot)=>slot==5 && singleMode?"Cambiar héroe":padActions[slot];
    void CaptureXbox()
    {
        submit=false;
        if(Keyboard.current?.escapeKey.wasPressedThisFrame==true || Controller.Tap(StartKey)) {
            padSlot=-1; padNote=""; return;
        }
        foreach(int bit in padBits) if(Controller.Tap(bit)) { SetPadButton(bit); return; }
    }

    // Positions on the 1536 x 1024 front view. The triggers have separate labels.
    static readonly Vector2[] padPoints={new(1180,410),new(1280,306),new(1076,306),new(1180,200),
        new(380,60),new(1156,60),new(380,-64),new(1156,-64),new(658,306)};
    void PadPicture(Rect r,int highlighted,bool captureButton)
    {
        GUI.DrawTexture(r,padImage);
        for(int j=0;j<padBits.Length;j++) {
            Vector2 p=r.position+padPoints[j]*(r.width/1536);
            bool shoulder=j>=4 && j<=7;
            float w=shoulder?48:j==8?24:32,h=shoulder?24:w;
            var rect=new Rect(p.x-w/2,p.y-h/2,w,h);
            bool hot=highlighted==padBits[j] || captureButton && rect.Contains(Event.current.mousePosition);
            if(shoulder) {
                Box(rect,hot?Gold:InkBlue,1,10);
                TextAt(rect,padNames[j],13,hot?InkBlue:Cream,true,true);
            }
            if(hot) GUI.DrawTexture(rect,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,Ink(Gold),2,h/2);
            if(captureButton && GUI.Button(rect,GUIContent.none,GUIStyle.none)) {
                SetPadButton(padBits[j]); return;
            }
        }
    }
    void PadSettings(float x,float y)
    {
        int highlight=0;
        bool listening=padSlot>=0;
        if(listening) highlight=layouts[padPlayer][padSlot];
        TextAt(new Rect(x+24,y+72,432,26),"XBOX ONE   /   SERIES",15,Gold,true,true);
        TextAt(new Rect(x+482,y+72,158,26),"ACCIÓN",13,Lilac);
        int count=singleMode?1:2;
        for(int i=0;i<count;i++)
            TextAt(new Rect(x+652+112*i,y+72,102,26),"Jugador "+(i+1),14,i==0?Mint:Rose,true,true);
        for(int j=0;j<padBits.Length;j++) {
            float b=y+102+32*j;
            TextAt(new Rect(x+482,b,165,29),PadLabel(j),14,Cream);
            for(int i=0;i<count;i++) {
                var r=new Rect(x+652+112*i,b,102,29);
                if(listening) {
                    bool selected=i==padPlayer && j==padSlot;
                    Box(r,selected?Gold:"302841",1,8);
                    TextAt(r,selected?"...":XboxButton(i,j),14,selected?InkBlue:Lilac,true);
                } else {
                    if(Focused(r) || r.Contains(Event.current.mousePosition)) highlight=layouts[i][j];
                    if(Button(r,XboxButton(i,j))) { padSlot=j; padPlayer=i; padNote=""; }
                }
            }
        }
        PadPicture(new Rect(x+30,y+132,420,280),highlight,listening);
        if(listening) {
            TextAt(new Rect(x+22,y+413,856,32),"Pulsa un botón del mando o elígelo en la imagen.",16,Gold,true);
            TextAt(new Rect(x+22,y+452,856,32),"Esc o Menú para cancelar",14,Lilac,true);
            return;
        }
        if(!singleMode && Button(new Rect(x+482,y+398,190,33),"Mando 1   "+(swapPads?"P2":"P1")+"    /    2   "+(swapPads?"P1":"P2"))) {
            swapPads=!swapPads;
            PlayerPrefs.SetInt("xbox.swap",swapPads?1:0); PlayerPrefs.Save();
        }
        if(Button(new Rect(x+682,y+398,184,33),"Restablecer mando")) {
            for(int i=0;i<count;i++) { layouts[i]=DefaultXbox(true); SaveXbox(i); }
            padNote="Botones originales restaurados.";
        }
        if(Button(new Rect(x+30,y+418,140,30),"Salto con RB")) {
            for(int i=0;i<count;i++) { layouts[i]=DefaultXbox(false); SaveXbox(i); }
            padNote="Distribución alternativa aplicada.";
        }
        if(Button(new Rect(x+180,y+418,270,30),"Reaparecer en arcos N3   "+(arches?"Sí":"No"))) arches=!arches;
        TextAt(new Rect(x+10,y+456,880,30),padNote!=""?padNote:"Elige una acción. Si el botón ya está asignado, se intercambiarán los controles.",14,Lilac,true);
    }
}
