using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public TMP_Text clock, lives, lossReason, result;
    public Button startGame, pause, restart, resume, retry, again, resetPaused;
    public GameObject paused, won, lost;
    void Awake()
    {
        // All restart buttons use the same reset so no scene reload is needed.
        foreach (Button b in new[] {startGame,restart,retry,again,resetPaused})
            b.onClick.AddListener(() => GameManager.Instance.StartRound());
        foreach (Button b in new[] {pause,resume})
            b.onClick.AddListener(() => GameManager.Instance.TogglePause());
    }

    public void Refresh(int count, float seconds)
    {
        int t = Mathf.CeilToInt(seconds);
        clock.text = $"{t/60:00}:{t%60:00}";
        lives.text = "LIVES   " + count;
        lossReason.text = count == 0 ? "No lives left" : "Time ran out";
        result.text = clock.text + " remaining     /     " + count + (count == 1 ? " life" : " lives");
    }

    public void Show(GameManager.Mode mode)
    {
        startGame.gameObject.SetActive(mode == GameManager.Mode.Ready);
        restart.gameObject.SetActive(mode == GameManager.Mode.Running);
        pause.gameObject.SetActive(mode == GameManager.Mode.Running);
        paused.SetActive(mode == GameManager.Mode.Paused);
        won.SetActive(mode == GameManager.Mode.Won);
        lost.SetActive(mode == GameManager.Mode.Lost);
    }
}
