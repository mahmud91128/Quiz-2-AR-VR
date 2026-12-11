using System.Collections;
using UnityEngine;

// Optional regression run for the Windows player. Normal launches skip these checks.
public class MazeChecks : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod]
    static void Boot()
    {
        if (!Application.isEditor && System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-mazeTest") >= 0)
            new GameObject("Test runner").AddComponent<MazeChecks>();
    }

    int errors;
    void Check(bool ok, string test)
    {
        if (!ok) errors++;
        Debug.Log((ok ? "PASS " : "FAIL ") + test);
    }

    IEnumerator Check3D(GameManager g)
    {
        var body = g.cube.GetComponent<Rigidbody>();
        var start = body.position;
        yield return new WaitForSeconds(.5f);
        foreach (var star in g.stars)
            Check(Vector2.Distance(star.transform.position,star.patrolPoints[0]) > .1f,star.name);
        if (g.gameObject.scene.name == "RubyRun3D")
        {
            body.position = g.stars[0].GetComponent<Rigidbody>().position;
            yield return new WaitForSecondsRealtime(.2f);
            Check(g.Lives == 2 && Vector3.Distance(start,body.position)<.01f, "enemy hit and respawn");
            body.position = FindObjectOfType<FinishBox>().transform.position;
            yield return new WaitForSecondsRealtime(.2f);
            Check(g.State == GameManager.Mode.Won, "green exit");
            Debug.Log("Maze check failures = "+errors);
            Application.Quit(errors);
            yield break;
        }
        g.ui.pause.onClick.Invoke();
        float t=g.Remaining;
        yield return new WaitForSecondsRealtime(.15f);
        Check(!g.Playing && g.Remaining==t,"pause");
        g.ui.resume.onClick.Invoke();
        Check(g.Playing,"resume");
        var direction = typeof(PlayerCube).GetField("direction", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        for (int i=0;i<60;i++)
        {
            direction.SetValue(g.cube,Vector2.right);
            g.cube.SendMessage("FixedUpdate");
            yield return new WaitForFixedUpdate();
        }
        Check(body.position.x < -1.83f && body.position.x > -2f,"solid box");
        for(int i=1;i<=3;i++)
        {
            body.position=g.stars[0].GetComponent<Rigidbody>().position;
            yield return new WaitForSecondsRealtime(.2f);
            Check(g.Lives==3-i,"3D hit "+i);
            if(i==3) break;
            Check(Vector3.Distance(start,body.position)<.01f && g.cube.Protected,"respawn");
            g.Hit();
            Check(g.Lives==3-i,"shield");
            yield return new WaitForSecondsRealtime(1.1f);
        }
        Check(g.State==GameManager.Mode.Lost,"lives");
        g.duration=.25f;
        g.ui.retry.onClick.Invoke();
        yield return new WaitForSecondsRealtime(.6f);
        Check(g.State==GameManager.Mode.Lost && g.Remaining==0,"timeout");
        g.duration=60;
        g.ui.retry.onClick.Invoke();
        body.position=FindObjectOfType<FinishBox>().transform.position;
        yield return new WaitForSecondsRealtime(.3f);
        Check(g.State==GameManager.Mode.Won,"finish");
        Debug.Log("Maze check failures = "+errors);
        Application.Quit(errors);
    }

    IEnumerator Start()
    {
        yield return null;
        var g = GameManager.Instance;
        Check(g.State == GameManager.Mode.Ready, "ready");
        g.ui.startGame.onClick.Invoke();
        if (g.cube)
        {
            yield return Check3D(g);
            yield break;
        }
        var body = g.player.GetComponent<Rigidbody2D>();
        Vector2 start = body.position;
        yield return new WaitForSeconds(.4f);
        foreach (var enemy in g.enemies)
            Check(Vector2.Distance(enemy.transform.position,enemy.patrolPoints[0]) > .1f, enemy.name);
        g.ui.pause.onClick.Invoke();
        float t = g.Remaining;
        yield return new WaitForSecondsRealtime(.15f);
        Check(t == g.Remaining && !g.Playing, "pause");
        g.ui.resume.onClick.Invoke();
        Check(g.Playing, "resume");

        // Apply direct physics motion to test both an inner wall and the outer frame.
        g.player.enabled = false;
        for (int i=0;i<70;i++)
        {
            body.MovePosition(body.position + Vector2.right*.07f);
            yield return new WaitForFixedUpdate();
        }
        Check(body.position.x < -1.77f && body.position.x > -2, "divider");
        for (int i=0;i<25;i++)
        {
            body.MovePosition(body.position + Vector2.down*.07f);
            yield return new WaitForFixedUpdate();
        }
        Check(body.position.y > -3.2f && body.position.y < -3, "border");
        g.player.enabled = true;
        for (int i=1;i<=3;i++)
        {
            body.position = g.enemies[0].GetComponent<Rigidbody2D>().position;
            yield return new WaitForSecondsRealtime(.14f);
            Check(g.Lives == 3-i, "hit "+i);
            if (i<3)
            {
                Check(Vector2.Distance(body.position,start)<.01f && g.player.Protected, "respawn");
                g.Hit();
                Check(g.Lives == 3-i, "shield");
                yield return new WaitForSecondsRealtime(1.1f);
            }
        }
        Check(g.State == GameManager.Mode.Lost, "lost lives");
        g.duration=.25f;
        g.ui.retry.onClick.Invoke();
        yield return new WaitForSecondsRealtime(.6f);
        Check(g.State == GameManager.Mode.Lost && g.Lives==3 && g.Remaining==0, "time out");
        g.duration=60;
        g.ui.retry.onClick.Invoke();
        body.position = FindObjectOfType<FinishPoint>().transform.position;
        yield return new WaitForSecondsRealtime(.25f);
        Check(g.State == GameManager.Mode.Won && g.ui.won.activeSelf, "win");
        Debug.Log("Maze check failures = "+errors);
        Application.Quit(errors);
    }
}



