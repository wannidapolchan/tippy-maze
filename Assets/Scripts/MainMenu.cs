using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject howToPlayPanel;

    void Start()
    {
        Time.timeScale = 1f;
        if (howToPlayPanel != null) howToPlayPanel.SetActive(false);
    }

    public void Play()          { SceneManager.LoadScene("Level1"); }
    public void ShowHowToPlay() { howToPlayPanel.SetActive(true); }
    public void HideHowToPlay() { howToPlayPanel.SetActive(false); }

    public void Quit()
    {
        Debug.Log("Quit");     // Quit does nothing in the editor, only in the built game
        Application.Quit();
    }
}