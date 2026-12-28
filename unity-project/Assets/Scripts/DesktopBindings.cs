using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public partial class KnotGame
{
    // Negative values identify mouse buttons, positive values are Input System keys.
    const int LeftMove=6, PortalKey=10, MapKey=22, PortalAlt=23, ChangeHero=24, FlyKey=25;
    const int PlayerStride=11;
    static readonly string[] actionLabels={"Habilidad 1","Habilidad 2","Habilidad 3","Habilidad 4","Saltar","Altar",
        "Izquierda","Derecha","Arriba","Abajo","Portal","Mapa","Portal alternativo","Cambiar héroe","Vuelo libre"};
    public static int[] DefaultBindings() => new int[]{
        (int)Key.Digit1,(int)Key.Digit2,(int)Key.Digit3,(int)Key.Digit4,(int)Key.Space,(int)Key.Enter,
        (int)Key.LeftArrow,(int)Key.RightArrow,(int)Key.UpArrow,(int)Key.DownArrow,(int)Key.Q,
        (int)Key.H,(int)Key.J,(int)Key.K,(int)Key.L,(int)Key.F,(int)Key.G,
        (int)Key.A,(int)Key.D,(int)Key.W,(int)Key.S,(int)Key.T,
        (int)Key.M,-1,(int)Key.Tab,(int)Key.V
    };
    int[] bindings=DefaultBindings();
    int soloMovement=1;
    // Older profiles can have the two movement groups exchanged. Resolve once,
    // so editing a single key during a game cannot switch the whole layout.
    public static int SoloMovementGroup(int[] map) =>
        map[LeftMove]==(int)Key.A && map[LeftMove+1]==(int)Key.D &&
        map[LeftMove+2]==(int)Key.W && map[LeftMove+3]==(int)Key.S?0:1;
    int capture=-1;
    string bindingNote="";
    public static int AssignBinding(int[] map,int action,int value)
    {
        int other=System.Array.IndexOf(map,value);
        if(other>=0) map[other]=map[action];
        map[action]=value;
        return other;
    }
    Texture2D keyboardMouse;
    void LoadBindings()
    {
        keyboardMouse=Resources.Load<Texture2D>("KeyboardMouse");
        for(int i=0;i<bindings.Length;i++) {
            int code=PlayerPrefs.GetInt("desktop.key."+i,bindings[i]);
            if(code>=-5 && code!=0 && code!=(int)Key.Escape &&
                (code<0 || System.Enum.IsDefined(typeof(Key),(Key)code))) AssignBinding(bindings,i,code);
        }
        soloMovement=Mathf.Clamp(PlayerPrefs.GetInt("desktop.soloMovement",SoloMovementGroup(bindings)),0,1);
    }
    void SaveBindings()
    {
        PlayerPrefs.SetInt("desktop.soloMovement",soloMovement);
        for(int i=0;i<bindings.Length;i++) PlayerPrefs.SetInt("desktop.key."+i,bindings[i]);
        PlayerPrefs.Save();
    }
    static ButtonControl DesktopButton(int code)
    {
        var m=Mouse.current;
        return code switch {
            -1=>m?.leftButton,-2=>m?.rightButton,-3=>m?.middleButton,
            -4=>m?.backButton,-5=>m?.forwardButton,_=>Keyboard.current?[(Key)code]
        };
    }
    bool UiClick {
        get {
            if(Mouse.current==null) return false;
            var p=Mouse.current.position.ReadValue();
            return suppressPortalClick || p.y>Screen.height*.72f && p.x>Screen.width*.78f;
        }
    }
    bool Held(int index)
    {
        int code=bindings[index];
        if(code==-1 && UiClick) return false;
        if(DesktopButton(code)?.isPressed==true) return true;
        int digit=code-(int)Key.Digit1;
        if(digit<0 || digit>3) return false;
        int pad=(int)Key.Numpad1+digit;
        return System.Array.IndexOf(bindings,pad)<0 && DesktopButton(pad)?.isPressed==true;
    }
    bool Tapped(int index) => !(bindings[index]==-1 && UiClick) && DesktopButton(bindings[index])?.wasPressedThisFrame==true;
    Vector2 WalkKeys(int i)
    {
        int b=PlayerStride*i+LeftMove;
        return new Vector2((Held(b+1)?1:0)-(Held(b)?1:0),(Held(b+2)?1:0)-(Held(b+3)?1:0));
    }
    string KeyLabel(int index,bool shortName=false)
    {
        int code=bindings[index];
        if(code<0) return shortName?"R"+(-code):"Ratón "+(-code);
        Key k=(Key)code;
        if(code>=(int)Key.A && code<=(int)Key.Z) return k.ToString();
        if(code>=(int)Key.Digit1 && code<=(int)Key.Digit0) return k.ToString().Substring(5);
        return k switch {
            Key.LeftArrow=>shortName?"Iz":"Flecha izq.",Key.RightArrow=>shortName?"De":"Flecha der.",
            Key.UpArrow=>shortName?"Ar":"Flecha arriba",Key.DownArrow=>shortName?"Ab":"Flecha abajo",
            Key.Space=>shortName?"Esp":"Espacio",Key.Enter=>shortName?"Ent":"Intro",
            Key.LeftShift=>"MayI",Key.RightShift=>"MayD",Key.LeftCtrl=>"CtrI",Key.RightCtrl=>"CtrD",
            _=>DesktopButton(code)?.displayName ?? k.ToString()
        };
    }
    void CaptureBinding()
    {
        var kb=Keyboard.current;
        if(kb?.escapeKey.wasPressedThisFrame==true || Controller.Tap(East)) {
            capture=-1; bindingNote=""; return;
        }
        int code=0;
        if(kb!=null) foreach(var key in kb.allKeys)
            if(key.wasPressedThisFrame) { code=(int)key.keyCode; break; }
        // Left clicks belong to the illustration. The left mouse button has its own target.
        for(int m=-2;m>=-5;m--) if(DesktopButton(m)?.wasPressedThisFrame==true) code=m;
        if(code!=0) CommitDesktop(code);
    }
    void CommitDesktop(int code)
    {
        if(code==(int)Key.Escape) { capture=-1; bindingNote=""; return; }
        int other=AssignBinding(bindings,capture,code);
        bindingNote=other>=0 && other!=capture?"Controles intercambiados y guardados.":"Control guardado.";
        capture=-1;
        SaveBindings();
    }
    // Hit areas in the original illustration, independent of texture import resolution.
    static readonly System.Collections.Generic.Dictionary<int,Rect> keyAreas=BuildKeyAreas();
    static System.Collections.Generic.Dictionary<int,Rect> BuildKeyAreas()
    {
        var areas=new System.Collections.Generic.Dictionary<int,Rect>();
        void Row(float y,int[] edges,params Key[] row) {
            for(int i=0;i<row.Length;i++)
                areas.Add((int)row[i],new Rect(edges[i],y,edges[i+1]-edges[i],94));
        }
        Row(53,new[]{161,290},Key.Escape);
        Row(53,new[]{374,476,578,680,781},Key.F1,Key.F2,Key.F3,Key.F4);
        Row(53,new[]{808,912,1015,1116,1218},Key.F5,Key.F6,Key.F7,Key.F8);
        Row(53,new[]{1250,1353,1455,1556,1660},Key.F9,Key.F10,Key.F11,Key.F12);
        Row(156,new[]{80,200,325,443,559,673,786,897,1008,1119,1228,1334,1441,1547,1752},
            Key.Backquote,Key.Digit1,Key.Digit2,Key.Digit3,Key.Digit4,Key.Digit5,Key.Digit6,Key.Digit7,Key.Digit8,Key.Digit9,Key.Digit0,Key.Minus,Key.Equals,Key.Backspace);
        Row(255,new[]{80,245,364,484,602,717,831,945,1055,1165,1274,1385,1491,1596,1752},
            Key.Tab,Key.Q,Key.W,Key.E,Key.R,Key.T,Key.Y,Key.U,Key.I,Key.O,Key.P,Key.LeftBracket,Key.RightBracket,Key.Backslash);
        Row(352,new[]{80,282,401,520,635,750,864,976,1086,1194,1302,1410,1516,1752},
            Key.CapsLock,Key.A,Key.S,Key.D,Key.F,Key.G,Key.H,Key.J,Key.K,Key.L,Key.Semicolon,Key.Quote,Key.Enter);
        Row(450,new[]{80,337,456,572,686,800,911,1021,1130,1239,1346,1450,1569,1668},
            Key.LeftShift,Key.Z,Key.X,Key.C,Key.V,Key.B,Key.N,Key.M,Key.Comma,Key.Period,Key.Slash,Key.RightShift,Key.UpArrow);
        Row(547,new[]{80,214,343,469,1128,1243},Key.LeftCtrl,Key.LeftMeta,Key.LeftAlt,Key.Space,Key.RightAlt);
        Row(547,new[]{1356,1470,1569,1668,1766},Key.RightCtrl,Key.LeftArrow,Key.DownArrow,Key.RightArrow);
        areas.Add(-1,new Rect(1836,62,124,227));
        areas.Add(-2,new Rect(2022,62,116,227));
        areas.Add(-3,new Rect(1960,82,62,147));
        areas.Add(-4,new Rect(1830,345,88,83));
        areas.Add(-5,new Rect(1830,442,88,83));
        return areas;
    }
    public static Rect DesktopArea(int code,Rect picture)
    {
        if(!keyAreas.TryGetValue(code,out var r)) return default;
        float w=picture.width/2172f,h=picture.height/724f;
        return new Rect(picture.x+r.x*w+.5f,picture.y+r.y*h+.5f,r.width*w-1,r.height*h-1);
    }
    void DesktopPicture(Rect picture)
    {
        GUI.DrawTexture(picture,keyboardMouse);
        int selected=bindings[capture];
        foreach(int code in keyAreas.Keys) {
            var r=DesktopArea(code,picture);
            bool hover=r.Contains(Event.current.mousePosition);
            bool assigned=selected==code;
            if(code==-4 || code==-5) {
                Box(r,InkBlue,.95f,6);
                TextAt(r,"R"+(-code),12,Cream,true);
            }
            if(hover || assigned) {
                string tint=assigned?Gold:Mint;
                Box(r,tint,.29f,6);
                GUI.DrawTexture(r,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,Ink(tint),2,6);
            }
            if(GUI.Button(r,GUIContent.none,GUIStyle.none)) {
                CommitDesktop(code);
                return;
            }
        }
    }
    void EditBindings(float x,float y)
    {
        void Cell(int n,float a,float b) {
            if(Button(new Rect(a,b,116,30),capture==n?"...":KeyLabel(n))) {
                capture=n; bindingNote="";
            }
        }
        for(int i=0;i<2;i++) {
            float a=x+28+286*i;
            TextAt(new Rect(a,y+70,262,25),i==0?"JUGADOR 1":"JUGADOR 2",14,i==0?Mint:Rose,true,true);
            for(int n=0;n<11;n++) {
                float b=y+97+n*31;
                TextAt(new Rect(a,b,144,30),GuideSolo && n>=6 && n<=9?(i==soloMovement?"Mover ":"Apuntar ")+actionLabels[n]:actionLabels[n],13,Cream);
                Cell(i*PlayerStride+n,a+145,b);
            }
        }
        float right=x+600;
        TextAt(new Rect(right,y+70,270,25),"COMPARTIDOS",14,Gold,true,true);
        for(int n=0;n<4;n++) {
            float b=y+97+n*35;
            TextAt(new Rect(right,b,150,30),actionLabels[11+n],14,Cream);
            Cell(MapKey+n,right+154,b);
        }
        GUI.DrawTexture(new Rect(right,y+236,270,90),keyboardMouse,ScaleMode.ScaleToFit);
        TextAt(new Rect(right,y+324,270,22),"Ratón   1 Izquierdo   2 Derecho   3 Central",12,Cream,true);
        if(Button(new Rect(right,y+352,270,35),"Restablecer controles")) {
            bindings=DefaultBindings(); soloMovement=1; SaveBindings(); bindingNote="Controles originales restaurados.";
        }
        if(Button(new Rect(right,y+396,270,35),"Reaparecer en arcos N3   "+(arches?"Sí":"No"))) arches=!arches;
        if(GuideSolo) TextAt(new Rect(x+10,y+439,880,22),"En solitario, usa las teclas de movimiento y apunta con las de dirección o el ratón.",13,Lilac,true);
        TextAt(new Rect(x+10,y+(GuideSolo?458:450),880,36),bindingNote!=""?bindingNote:"Elige una acción y pulsa una tecla o botón del ratón. Los controles ocupados se intercambian.",14,Lilac,true);
    }
}
