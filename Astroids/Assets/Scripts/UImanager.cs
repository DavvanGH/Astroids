using UnityEngine;
using UnityEngine.SceneManagement;

public class UImanager : MonoBehaviour
{
    public void Quit() //Stänger av spelet.
    {
        Application.Quit();
        Debug.Log("If you see this in console, the quit button works.");
    }

    public void LoadGame()
    {
        SceneManager.LoadScene("MAIN Scene");
    }

    public void LoadHighScores()
    {
        SceneManager.LoadScene("HighScores");
    }

    public void LoadDavid()
    {
        SceneManager.LoadScene("David");
    }
}
