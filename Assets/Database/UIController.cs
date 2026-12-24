using UnityEngine;


public class UIController : MonoBehaviour
{
    public GameObject createAccountPanel;
    public GameObject loginPanel;
    public GameObject MainMenuPanel;

    public void ShowCreateAccountPanel()
    {
        createAccountPanel.SetActive(true);
        loginPanel.SetActive(false);
        MainMenuPanel.SetActive(false);
    }

    public void ShowLoginPanel()
    {
        createAccountPanel.SetActive(false);
        loginPanel.SetActive(true);
        MainMenuPanel.SetActive(false);
    }

    public void showMainMenu()
    {
        createAccountPanel.SetActive(false);
        loginPanel.SetActive(false);
        MainMenuPanel.SetActive(true);
    }
}