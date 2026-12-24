using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public GameObject pausePanel;
    public GameObject player;
    public GameObject healthBar;
    private bool isPaused = false;
    private float playtime;

    private void Start()
    {
        healthBar.SetActive(true);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }

        if (!isPaused)
        {
            playtime += Time.deltaTime;
        }
    }

    void TogglePause()
    {
        isPaused = !isPaused;
        pausePanel.SetActive(isPaused);

        //  Show/Hide health bar depending on pause state
        healthBar.SetActive(!isPaused);

        Time.timeScale = isPaused ? 0 : 1;
    }

    public void ResumeGame()
    {
        isPaused = false;
        pausePanel.SetActive(false);
        healthBar.SetActive(true);
        Time.timeScale = 1;
    }

    public void BackToMainMenu()
    {
        // Save player data
        Vector2 position = player.transform.position;
        string currentScene = SceneManager.GetActiveScene().name;

        PlayerPrefs.SetFloat("LoadX", position.x);
        PlayerPrefs.SetFloat("LoadY", position.y);
        PlayerPrefs.SetInt("LoadPlaytime", Mathf.FloorToInt(playtime));
        PlayerPrefs.SetInt("IsNewGame", 0);
        PlayerPrefs.Save();

        SaveGameManager.SaveGame(MainMenuManager.currentUser, position, currentScene, Mathf.FloorToInt(playtime));

        Time.timeScale = 1;
        SceneManager.LoadScene("MAIN MENU");
    }
}
