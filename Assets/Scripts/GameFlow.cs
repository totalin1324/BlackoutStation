using UnityEngine;
using UnityEngine.SceneManagement;

// Game result: Clear (reached the exit) or Game Over (caught too many times)
// Shows the result panel, stops the game, and handles Retry / Title buttons.
public class GameFlow : MonoBehaviour
{
    public static GameFlow instance;

    [Header("UI")]
    public GameObject clearPanel;
    public GameObject gameOverPanel;

    [Header("Rules")]
    public int maxCaught = 3;                      // temporary value
    public string titleSceneName = "TitleScene";

    public bool isOver = false;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        Time.timeScale = 1f;
        clearPanel.SetActive(false);
        gameOverPanel.SetActive(false);
    }

    // Called by RespawnManager every time the player is caught
    public void OnPlayerCaught(int caughtCount)
    {
        if (caughtCount >= maxCaught) EndGame(gameOverPanel);
    }

    // Called by ExitZone
    public void Clear()
    {
        SoundManager.Play(SoundManager.instance.clear);
        EndGame(clearPanel);
    }

    void EndGame(GameObject panel)
    {
        if (isOver) return;
        isOver = true;

        panel.SetActive(true);
        Time.timeScale = 0f;                       // freeze drones and the player
        Cursor.lockState = CursorLockMode.None;    // free the mouse for the buttons
        Cursor.visible = true;
    }

    // Button functions
    public void Retry()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ToTitle()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(titleSceneName);
    }
}
