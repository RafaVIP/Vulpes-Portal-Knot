using System;
using UnityEngine;

// The authored axes are metres from bottom left. Simulation coordinates are relative to spawn.
[Serializable]
public sealed class AtlasPlan
{
    [Serializable] public class Floor {
        public float x,y,w,pulley;
        public string kind;
        public int node;
    }
    [Serializable] public class Layer {
        public float x,y,w,h;
        public string file,kind;
    }
    [Serializable] public class Lift { public float x,y,end; }
    [Serializable] public class Lock { public float x,y,h; public string kind; }
    [Serializable] public class Light { public float x,y,size; public string color,kind; }
    public string name;
    public float ox,oy,w,h;
    public Floor[] floors;
    public Layer[] tiles,parts;
    public Lift[] lifts;
    public Lock[] gates;
    public Vector2[] teeth,spikes;
    public Light[] lights;
    public int[] nests;
    [NonSerialized] public string folder;
    [NonSerialized] public KnotGame.Island[] route;
    public Vector2 Local(float x,float y) => new Vector2(x-ox,y-oy);
    static readonly AtlasPlan[] plans=new AtlasPlan[10];
    static readonly bool[] checkedPlan=new bool[10];
    public static AtlasPlan Load(int level)
    {
        int index=level-1;
        if(checkedPlan[index]) return plans[index];
        string dir="Atlas/N"+level.ToString("00")+"/";
        var json=Resources.Load<TextAsset>(dir+"plan");
        checkedPlan[index]=true;
        if(!json) return null;
        var a=JsonUtility.FromJson<AtlasPlan>(json.text);
        a.folder=dir;
        a.route=new KnotGame.Island[a.floors.Length-1];
        for(int j=1;j<a.floors.Length;j++){
            var f=a.floors[j];
            a.route[j-1]=new KnotGame.Island(f.x-a.ox,f.y-a.oy,f.w,f.node);
        }
        return plans[index]=a;
    }

    public bool Lethal(Vector2 position)
    {
        float x=position.x+ox,feet=position.y+oy-.5f;
        if(feet<=.94f) return true;
        foreach(var tip in teeth)
            if(Mathf.Abs(x-tip.x)<.3f && feet<=tip.y && feet>tip.y-2.6f) return true;
        return false;
    }
}
