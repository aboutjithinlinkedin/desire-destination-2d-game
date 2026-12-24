using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    public void LoadRegistrationScene()
    {
        SceneManager.LoadScene("RegScene"); 
    }
    public void ExitGame()
    {
        Debug.Log("Exit Game pressed!"); 
        Application.Quit(); 
    }
}
