using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class BootTests
{
    [UnityTest]
    public IEnumerator LocalStart()
    {
        yield return SceneManager.LoadSceneAsync("00_Boot");
        yield return null;
        yield return null;
        var game=Object.FindAnyObjectByType<KnotGame>();
        Assert.IsNotNull(game);
        Assert.AreEqual("01_Lobby",SceneManager.GetActiveScene().name);
        game.SendMessage("Play",new GameState());
        yield return null;
        yield return new WaitForSeconds(.6f);
        Assert.IsTrue(SceneManager.GetSceneByName("N01").isLoaded);
        Assert.AreEqual(2,Object.FindObjectsByType<Rigidbody2D>().Length);
        Assert.Greater(GameObject.Find("P1").transform.position.y,0);
        game.SendMessage("Lobby");
        Object.Destroy(game.gameObject);
    }
}
