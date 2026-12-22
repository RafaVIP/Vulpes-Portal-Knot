using UnityEngine;
using UnityEngine.InputSystem;

public partial class KnotGame
{
    bool solo, flight;
    int party => solo?1:2;
    int Hero(int i) => solo?portrait:Rules.Hero(s.roster,i);
    int Slots => solo?4:Rules.Slots(s.levelId);
    void SoloControls()
    {
        var kb=Keyboard.current;
        var pad=Gamepad.current;
        if(kb?.tabKey.wasPressedThisFrame==true || pad?.leftShoulder.wasPressedThisFrame==true) {
            SelectHero((portrait+1)%3);
            s.slam=false;
            dash[0]=0;
            System.Array.Clear(s.cooldown,0,4);
        }
        if(kb?.vKey.wasPressedThisFrame==true || pad?.leftTrigger.wasPressedThisFrame==true) {
            flight=!flight;
            bodies[0].bodyType=flight?RigidbodyType2D.Kinematic:RigidbodyType2D.Dynamic;
            bodies[0].linearVelocity=Vector2.zero;
            Tone(flight?1.65f:.9f);
        }
    }
    void StartSolo()
    {
        solo=true;
        Play(new GameState{levelId=page});
    }
}
