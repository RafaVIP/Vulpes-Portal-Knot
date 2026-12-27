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
