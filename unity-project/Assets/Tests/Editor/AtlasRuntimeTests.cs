using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class AtlasRuntimeTests
{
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
            if(plan==null) continue;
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
                System.Array.FindAll(Object.FindObjectsByType<PlatformEffector2D>(FindObjectsSortMode.None),e=>e.name=="Superficie").Length);
            var state=(GameState)typeof(KnotGame).GetField("s",System.Reflection.BindingFlags.NonPublic |
                System.Reflection.BindingFlags.Instance).GetValue(game);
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
        }
        game.SendMessage("Lobby");
        Object.Destroy(game.gameObject);
        yield return new ExitPlayMode();
    }
}
