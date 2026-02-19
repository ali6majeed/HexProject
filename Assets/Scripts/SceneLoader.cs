using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public void LoadScene(string sceneName)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }

    public void LoadBattle()
    {
        LoadScene("BattleScene");
    }

    public void LoadHome()
    {
        LoadScene("HomeScene");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}