using UnityEngine;
using UnityEngine.SceneManagement;

// Title screen: the Start and Quit buttons call these functions (Button > On Click)
public class TitleMenu : MonoBehaviour
{
    public string gameSceneName = "SampleScene";

    void Start()
    {
        Time.timeScale = 1f;                       // in case we came back from a paused game
        Cursor.lockState = CursorLockMode.None;    // the mouse must be free to click buttons
        Cursor.visible = true;
    }

    public void StartGame()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    public void QuitGame()
    {
        Debug.Log("Quit");                         // Application.Quit does nothing in the Editor
        Application.Quit();
    }
}
