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
    int capture=-1;
    bool waitForRelease;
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
    }
    void SaveBindings()
    {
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
    bool Held(int index) => !(bindings[index]==-1 && UiClick) && DesktopButton(bindings[index])?.isPressed==true;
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
        if(waitForRelease) {
            var left=Mouse.current?.leftButton;
            waitForRelease=left!=null && (left.isPressed || left.wasPressedThisFrame);
        } else {
            for(int m=-1;m>=-5;m--) if(DesktopButton(m)?.wasPressedThisFrame==true) code=m;
        }
        if(code==0) return;
        int other=AssignBinding(bindings,capture,code);
        bindingNote=other>=0 && other!=capture?"Controles intercambiados y guardados.":"Control guardado.";
        capture=-1;
        SaveBindings();
    }
    void EditBindings(float x,float y)
    {
        void Cell(int n,float a,float b) {
            if(Button(new Rect(a,b,116,30),capture==n?"...":KeyLabel(n))) {
                capture=n; waitForRelease=true; bindingNote="";
            }
        }
        for(int i=0;i<2;i++) {
            float a=x+28+286*i;
            TextAt(new Rect(a,y+70,262,25),i==0?"JUGADOR 1":"JUGADOR 2",14,i==0?Mint:Rose,true,true);
            for(int n=0;n<11;n++) {
                float b=y+97+n*31;
                TextAt(new Rect(a,b,144,30),actionLabels[n],14,Cream);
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
            bindings=DefaultBindings(); SaveBindings(); bindingNote="Controles originales restaurados.";
        }
        if(Button(new Rect(right,y+396,270,35),"Reaparecer en arcos N3   "+(arches?"Sí":"No"))) arches=!arches;
        if(singleMode) TextAt(new Rect(x+10,y+439,880,22),"En solitario puedes moverte con los controles de ambos jugadores.",13,Lilac,true);
        TextAt(new Rect(x+10,y+(singleMode?458:450),880,36),bindingNote!=""?bindingNote:"Elige una acción y pulsa una tecla o botón del ratón. Los controles ocupados se intercambian.",14,Lilac,true);
    }
}
