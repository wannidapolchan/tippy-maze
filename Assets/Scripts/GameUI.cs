using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameUI : MonoBehaviour
{
    [Header("HUD")]
    public TMP_Text levelText;
    public TMP_Text timerText;
    public TMP_Text fallsText;

    [Header("Panels")]
    public GameObject pausePanel;
    public GameObject winPanel;
    public TMP_Text winTitleText;
    public TMP_Text winStatsText;
    public GameObject nextLevelButton;

    float timer = 0f;
    bool paused = false;
    bool finished = false;

    void OnEnable()
    {
        GameManager.OnRespawn += UpdateFalls;
        GameManager.OnLevelComplete += StopTimer;   // ball reached the goal
        GameManager.OnShowWinScreen += ShowWin;     // after the win camera move
    }

    void OnDisable()
    {
        GameManager.OnRespawn -= UpdateFalls;
        GameManager.OnLevelComplete -= StopTimer;
        GameManager.OnShowWinScreen -= ShowWin;
    }

    void Start()
    {
        levelText.text = "Level " + SceneManager.GetActiveScene().buildIndex;
        pausePanel.SetActive(false);
        winPanel.SetActive(false);
        UpdateFalls();
    }

    void Update()
    {
        if (!finished && !paused)
        {
            timer += Time.deltaTime;
            timerText.text = FormatTime(timer);
        }

        bool pausePressed =
            (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) ||
            (Gamepad.current != null && Gamepad.current.startButton.wasPressedThisFrame);

        if (pausePressed && !finished) TogglePause();
    }

    string FormatTime(float t)
    {
        int minutes = (int)(t / 60f);
        int seconds = (int)(t % 60f);
        return minutes + ":" + seconds.ToString("00");
    }

    void UpdateFalls()
    {
        int falls = GameManager.Instance != null ? GameManager.Instance.falls : 0;
        fallsText.text = "Falls: " + falls;
    }

    void StopTimer()
    {
        finished = true;
    }

    void ShowWin()
    {
        winPanel.SetActive(true);

        bool last = GameManager.Instance.IsLastLevel();
        winTitleText.text = last ? "You Win!" : "Level Complete!";
        winStatsText.text = "Time " + FormatTime(timer) + "    Falls " + GameManager.Instance.falls;
        if (nextLevelButton != null) nextLevelButton.SetActive(!last);
    }

    // ----- buttons -----
    public void TogglePause()
    {
        paused = !paused;
        pausePanel.SetActive(paused);
        Time.timeScale = paused ? 0f : 1f;
    }

    public void Resume()       { if (paused) TogglePause(); }
    public void Restart()      { GameManager.Instance.RestartLevel(); }
    public void NextLevel()    { GameManager.Instance.LoadNextLevel(); }
    public void GoToMainMenu() { GameManager.Instance.LoadMainMenu(); }
}