using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class StartLoader : MonoBehaviour
{
    public Button startButton;
    public Slider progressBar;
    public float loadDuration = 3f; // Duration to fill the bar

    void Start()
    {
        progressBar.gameObject.SetActive(false); // Hide at start
        startButton.onClick.AddListener(OnStartClicked);
    }

    void OnStartClicked()
    {
        startButton.gameObject.SetActive(false); // Hide the button
        progressBar.gameObject.SetActive(true);  // Show the bar
        StartCoroutine(FakeLoadProgress());
    }

    IEnumerator FakeLoadProgress()
    {
        float elapsed = 0f;
        while (elapsed < loadDuration)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / loadDuration);
            progressBar.value = progress;
            yield return null;
        }

        // After the bar is full, load the main scene
        SceneManager.LoadScene("RegScene");
    }
}
