using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    // other scripts listen to these
    public static event Action OnLevelComplete;
    public static event Action OnRespawn;
    public static event Action OnJump;
    public static event Action OnShowWinScreen;
    public int falls = 0;
    public bool levelDone = false;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
    }

    public void BallFell()
    {
        if (levelDone) return;
        falls++;
        OnRespawn?.Invoke();
    }

    public void BallJumped()
    {
        OnJump?.Invoke();
    }

    public void LevelComplete()
    {
        if (levelDone) return;
        levelDone = true;

        BoardTilt board = FindAnyObjectByType<BoardTilt>();
        if (board != null) board.canTilt = false;

        OnLevelComplete?.Invoke();
    }

    public bool IsLastLevel()
    {
        int index = SceneManager.GetActiveScene().buildIndex;
        return index >= SceneManager.sceneCountInBuildSettings - 1;
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadNextLevel()
    {
        Time.timeScale = 1f;
        if (IsLastLevel()) LoadMainMenu();
        else SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
    public void ShowWinScreen()
    {
        OnShowWinScreen?.Invoke();
    }
}