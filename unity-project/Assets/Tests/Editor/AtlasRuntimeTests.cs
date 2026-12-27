using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class AtlasRuntimeTests
{
    const System.Reflection.BindingFlags Instance=System.Reflection.BindingFlags.NonPublic |
        System.Reflection.BindingFlags.Instance;

    static void CrossLocks(KnotGame game,GameState state,AtlasPlan plan,Rigidbody2D p,Rigidbody2D partner)
    {
        var shoot=typeof(KnotGame).GetMethod("Shoot",Instance);
        var cross=typeof(KnotGame).GetMethod("ChapterGates",Instance);
        var dash=(float[])typeof(KnotGame).GetField("iceBurst",Instance).GetValue(game);
        for(int i=0;i<plan.gates.Length;i++){
            var g=plan.gates[i];
            var landing=plan.Local(g.x,g.y+.52f);
            string label=plan.name+" "+g.kind+" "+landing;
            if(g.kind=="F"){
                state.roster=Rules.Pair(0,1);
                state.castSide=1;
                state.portalDelay=0;
                p.position=partner.position=landing;
                shoot.Invoke(game,new object[]{0,Vector2.down});
                shoot.Invoke(game,new object[]{0,Vector2.up});
                game.SendMessage("Traverse");
                Assert.AreEqual(landing.y+g.h,p.position.y,.15f,label);
                Assert.AreEqual(p.position.y,partner.position.y,.15f,label);
                continue;
            }
            state.roster=Rules.Pair(g.kind=="D"?2:1,0);
            p.position=landing+Vector2.left;
            cross.Invoke(game,new object[]{0,Vector2.right});
            Assert.Less(p.position.x,landing.x-1,label);
            if(g.kind=="D"){
                dash[0]=HeroStats.DashSpeed;
                cross.Invoke(game,new object[]{0,Vector2.right*dash[0]});
                Assert.Greater(p.position.x,landing.x+1,label);
                dash[0]=0;
            } else {
                var sword=state.arts[1];
                sword.owner=0; sword.dir=Vector2.right; sword.left=.23f;
                cross.Invoke(game,new object[]{0,Vector2.right});
                Assert.AreNotEqual(0,state.openWalls&(1<<i),label);
                var animate=typeof(KnotGame).GetMethod("MechanismArt",Instance);
                animate.Invoke(game,new object[]{state.weatherTime});
                Assert.IsNotNull(GameObject.Find("Esquirla de jade"),label);
                animate.Invoke(game,new object[]{state.weatherTime+1f});
                var debris=(ICollection)typeof(KnotGame).GetField("rubble",Instance).GetValue(game);
                Assert.Zero(debris.Count,label);
                sword.left=0;
            }
        }
    }

    // Opt-in GPU review. Render through the live gameplay camera at a 16:9 fullscreen resolution.
    static void Review(KnotGame game,AtlasPlan plan,int chapter)
    {
        string dir=System.Environment.GetEnvironmentVariable("KNOT_REVIEW");
        if(string.IsNullOrEmpty(dir)) return;
        System.IO.Directory.CreateDirectory(dir);
        var cam=game.GetComponent<Camera>();
        var origin=cam.transform.position;
        float zoom=cam.orthographicSize;
        var target=RenderTexture.GetTemporary(1920,1080,24);
        var image=new Texture2D(1920,1080,TextureFormat.RGB24,false);
        var previous=RenderTexture.active;
        var update=typeof(KnotGame).GetMethod("UpdateAtlasArt",Instance);
        try{
            cam.targetTexture=target;
            cam.orthographicSize=7;
            int index=0;
            void Shot(float x,float y){
                var centre=plan.Local(Mathf.Clamp(x,12.44f,plan.w-12.44f),Mathf.Clamp(y+1.8f,7,plan.h-7));
                cam.transform.position=new Vector3(centre.x,centre.y,-10);
                update.Invoke(game,new object[]{1.3f});
                cam.Render();
                RenderTexture.active=target;
                image.ReadPixels(new Rect(0,0,1920,1080),0,0);
                image.Apply();
                System.IO.File.WriteAllBytes(System.IO.Path.Combine(dir,$"N{chapter:00}-{index++:00}.jpg"),image.EncodeToJPG(96));
            }
            Shot(plan.ox,plan.oy);
            foreach(var f in plan.floors) if(f.node>=0) Shot(f.x,f.y);
            var end=plan.floors[plan.floors.Length-1];
            Shot(end.x,end.y);
            var seen=new System.Collections.Generic.HashSet<float>();
            foreach(var g in plan.gates) if(g.kind=="F" && seen.Add(g.x)) Shot(g.x,g.y);
            if(chapter==6) Shot(159,13);
            if(chapter==7) Shot(26,22);
            if(chapter==9) Shot(22,54);
        } finally {
            cam.targetTexture=null;
            cam.transform.position=origin;
            cam.orthographicSize=zoom;
            RenderTexture.active=previous;
            RenderTexture.ReleaseTemporary(target);
            Object.Destroy(image);
            update.Invoke(game,new object[]{0f});
        }
    }

    [UnityTest]
    public IEnumerator VisitChapters()
    {
        yield return new EnterPlayMode();
        yield return SceneManager.LoadSceneAsync("00_Boot");
        yield return null;
        yield return null;
        var game=Object.FindAnyObjectByType<KnotGame>();
        Assert.IsNotNull(game);
        for(int n=1;n<=10;n++){
            var plan=AtlasPlan.Load(n);
            Assert.IsNotNull(plan);
            game.SendMessage("Play",new GameState{levelId=n});
            yield return null;
            yield return null;
            yield return new WaitForFixedUpdate();
            Assert.IsTrue(SceneManager.GetSceneByName("N"+n.ToString("00")).isLoaded);
            var p=GameObject.Find("P1").GetComponent<Rigidbody2D>();
            Assert.IsTrue(p.simulated);
            Assert.IsNotNull(Physics2D.Raycast(Vector2.up,Vector2.down,1.1f,1<<8).collider);
            Assert.IsTrue(GameObject.Find("Salida").activeInHierarchy);
            Assert.IsTrue(GameObject.Find("Nodo").activeInHierarchy);
            Assert.AreEqual(plan.floors.Length+plan.lifts.Length,
                System.Array.FindAll(Object.FindObjectsByType<PlatformEffector2D>(),e=>e.name=="Superficie").Length);
            var state=(GameState)typeof(KnotGame).GetField("s",Instance).GetValue(game);
            Review(game,plan,n);
            var partner=GameObject.Find("P2").GetComponent<Rigidbody2D>();
            foreach(var floor in plan.floors){
                if(floor.node<0) continue;
                var landing=plan.Local(floor.x,floor.y+.55f);
                p.position=partner.position=landing;
                p.linearVelocity=partner.linearVelocity=Vector2.zero;
                game.SendMessage("FixedUpdate");
                Assert.Zero(state.transition,plan.name+" al llegar a "+landing+" pos "+state.position[0]);
                Assert.AreNotEqual(0,state.nodes&(1<<floor.node),plan.name);
            }
            Assert.AreEqual(Rules.Mask(n),state.nodes);
            Assert.IsTrue(Rules.ExitOpen(state));
            var mouths=new System.Collections.Generic.HashSet<Vector2>();
            foreach(var g in plan.gates) if(g.kind=="F"){
                mouths.Add(plan.Local(g.x,g.y));
                mouths.Add(plan.Local(g.x,g.y+g.h));
            }
            var finish=plan.floors[plan.floors.Length-1];
            mouths.Remove(plan.Local(finish.x,finish.y));
            var sprites=Object.FindObjectsByType<SpriteRenderer>();
            Assert.AreEqual(mouths.Count,System.Array.FindAll(sprites,r=>r.name=="Umbral de relevo").Length);
            Assert.AreEqual(plan.teeth.Length,System.Array.FindAll(sprites,r=>r.name=="Colmillo" && r.sprite).Length);
            Assert.AreEqual(3*plan.spikes.Length,System.Array.FindAll(sprites,r=>r.name=="Púa" && r.sprite).Length);
            Assert.IsNotNull(typeof(KnotGame).GetField("survey",Instance).GetValue(game));
            if(n==10) Assert.AreEqual(10,System.Array.FindAll(sprites,r=>r.name=="Fuego del eclipse").Length);
            if(n==3) Assert.AreEqual(plan.lights.Length,System.Array.FindAll(sprites,r=>r.name=="Llama de fragua").Length);
            CrossLocks(game,state,plan,p,partner);
            var tip=plan.teeth[0];
            p.position=plan.Local(tip.x,tip.y+.48f);
            game.SendMessage("FixedUpdate");
            Assert.AreEqual(-1,state.transition,"Púas de "+plan.name);
            Assert.IsFalse(p.simulated);
        }
        game.SendMessage("Lobby");
        Object.Destroy(game.gameObject);
        yield return new ExitPlayMode();
    }
}
