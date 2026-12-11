using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public enum Mode { Ready, Running, Paused, Won, Lost }
    public Mode State { get; private set; }
    public bool Playing => State == Mode.Running;
    public PlayerMovement player;
    public EnemyMovement[] enemies;
    public PlayerCube cube;
    public StarPatrol[] stars;
    public UIManager ui;
    public AudioManager sound;
    public ParticleSystem sparks;
    [Min(1)] public int startingLives = 3;
    [Min(1)] public float duration = 60;
    public int Lives { get; private set; }
    public float Remaining { get; private set; }

    void Awake() => Instance = this;
    void Start() => ResetRound(Mode.Ready);
    public void StartRound() => ResetRound(Mode.Running);

    void ResetRound(Mode mode)
    {
        Lives = startingLives;
        Remaining = duration;
        sparks.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        if (cube)
        {
            cube.ResetPlayer(false);
            foreach (var star in stars) star.ResetRoute();
        }
        else
        {
            player.ResetPlayer(false);
            foreach (var enemy in enemies) enemy.ResetRoute();
        }
        sound.ResetAudio();
        Change(mode);
    }

    // Freezing scaled time also freezes physics and the protection timer.
    void Change(Mode mode)
    {
        State = mode;
        Time.timeScale = Playing ? 1 : 0;
        sound.SetMusic(Playing);
        ui.Show(mode);
        ui.Refresh(Lives, Remaining);
    }

    public void TogglePause()
    {
        if (Playing) Change(Mode.Paused);
        else if (State == Mode.Paused) Change(Mode.Running);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F2) && cube)
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene("MazeEscape");
            return;
        }
        if (Input.GetKeyDown(KeyCode.F4) && gameObject.scene.name != "RubyRun3D")
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene("RubyRun3D");
            return;
        }
        if (Input.GetKeyDown(KeyCode.F3) && gameObject.scene.name != "MazeEscape3D")
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene("MazeEscape3D");
            return;
        }
        if (Input.GetKeyDown(KeyCode.Escape)) TogglePause();
        if (Input.GetKeyDown(KeyCode.Return) && !Playing && State != Mode.Paused) StartRound();
        if (!Playing) return;
        Remaining = Mathf.Max(0, Remaining - Time.deltaTime);
        ui.Refresh(Lives, Remaining);
        if (Remaining <= 0) Lose();
    }

    public void Hit()
    {
        if (!Playing || (cube ? cube.Protected : player.Protected)) return;
        sparks.transform.position = cube ? cube.transform.position : player.transform.position;
        sparks.Emit(22);
        sound.Play(sound.hit);
        Lives--;
        if (Lives <= 0) { Lose(); return; }
        if (cube) cube.ResetPlayer(true);
        else player.ResetPlayer(true);
        ui.Refresh(Lives, Remaining);
    }

    void Lose()
    {
        Change(Mode.Lost);
        sound.Play(sound.loss);
    }

    public void Win()
    {
        if (!Playing) return;
        Change(Mode.Won);
        sound.Play(sound.win);
    }
}





