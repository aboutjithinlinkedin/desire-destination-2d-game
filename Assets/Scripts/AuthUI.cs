using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class AuthUI : MonoBehaviour
{
    [Header("Register Inputs")]
    public TMP_InputField registerUsernameInput;
    public TMP_InputField registerPasswordInput;

    [Header("Login Inputs")]
    public TMP_InputField loginUsernameInput;
    public TMP_InputField loginPasswordInput;

    public DatabaseManager dbManager;

    [Header("Message UI")]
    public GameObject messagePanel;
    public TMP_Text messageText;

    public void OnRegisterSubmit()
    {
        string username = registerUsernameInput.text.Trim();
        string password = registerPasswordInput.text.Trim();

        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            ShowMessage("Username and password cannot be empty.", Color.yellow);
            return;
        }

        if (dbManager.RegisterUser(username, password))
        {
            ShowMessage("Account Created!", Color.white);
            // Set current user on registration (optional, if you auto-login)
            MainMenuManager.currentUser = username;
            StartCoroutine(DelayedSceneLoad());
        }
        else
        {
            ShowMessage("User already exists.", Color.red);
        }
    }

    public void OnLoginSubmit()
    {
        string username = loginUsernameInput.text.Trim();
        string password = loginPasswordInput.text.Trim();

        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            ShowMessage("Username and password cannot be empty.", Color.yellow);
            return;
        }

        if (dbManager.LoginUser(username, password))
        {
            // ✅ Set the logged-in user here
            MainMenuManager.currentUser = username;

            ShowMessage("Login successful!", Color.white);
            StartCoroutine(DelayedSceneLoad());
        }
        else
        {
            ShowMessage("Invalid username or password.", Color.red);
        }
    }

    void ShowMessage(string message, Color color)
    {
        messageText.text = message;
        messageText.color = color;
        messagePanel.SetActive(true);
        StopAllCoroutines();
        StartCoroutine(HideMessageAfterSeconds(2f));
    }

    IEnumerator HideMessageAfterSeconds(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        messagePanel.SetActive(false);
    }

    IEnumerator DelayedSceneLoad()
    {
        yield return new WaitForSeconds(1.5f); // Time to show the message
        SceneManager.LoadScene("MAIN MENU"); // Change this to your main menu scene name
    }
}
