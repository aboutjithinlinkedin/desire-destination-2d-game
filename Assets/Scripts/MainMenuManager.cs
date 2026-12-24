using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public string defaultStartScene = "TERRAIN 1"; // Replace with your actual first level name
    public string storyScene = "StoryScene";       // Name of your story scene
    public static string currentUser; // Set this from the login script

    public void StartNewGame()
    {
        // Save default game state into database (SQLite)
        SaveGameManager.SaveGame(currentUser, Vector2.zero, defaultStartScene, 0);

        // Also save to PlayerPrefs to help scene load logic
        PlayerPrefs.SetFloat("LoadX", 0f);
        PlayerPrefs.SetFloat("LoadY", 0f);
        PlayerPrefs.SetInt("IsNewGame", 1); // 1 means new game
        PlayerPrefs.Save();

        // Load the STORY SCENE instead of game directly
        SceneManager.LoadScene(storyScene);
    }

    public void LoadGame()
    {
        // Load from SQLite database
        var (position, level, playtime) = SaveGameManager.LoadGame(currentUser);

        // Pass values to PlayerPrefs for loading in the scene
        PlayerPrefs.SetFloat("LoadX", position.x);
        PlayerPrefs.SetFloat("LoadY", position.y);
        PlayerPrefs.SetInt("LoadPlaytime", playtime);
        PlayerPrefs.SetInt("IsNewGame", 0); // 0 means load game
        PlayerPrefs.Save();

        // Load the saved level
        SceneManager.LoadScene(level);
    }
}