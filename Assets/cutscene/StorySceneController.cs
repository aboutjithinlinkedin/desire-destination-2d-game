using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class StorySceneController : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI storyText;
    public Button continueButton;

    [Header("Fade Timing (seconds)")]
    public float totalFadeDuration = 8f;
    public float charFadeDuration = 1.5f;

    [Header("Button Blink Settings")]
    public float blinkSpeed = 1f; // seconds for one fade in/out cycle

    [Header("Story Settings")]
    [TextArea(3, 10)]
    public string[] storyLines;
    private int index = 0;

    private Coroutine blinkRoutine;

    void Start()
    {
        storyText.text = "";
        continueButton.gameObject.SetActive(false);
        StartCoroutine(FadeInLine());
    }

    IEnumerator FadeInLine()
    {
        storyText.text = storyLines[index];
        storyText.ForceMeshUpdate();

        TMP_TextInfo textInfo = storyText.textInfo;
        int charCount = textInfo.characterCount;

        if (charCount == 0)
        {
            ShowContinueButton();
            yield break;
        }

        // --- Initial transparency ---
        for (int i = 0; i < charCount; i++)
        {
            if (!textInfo.characterInfo[i].isVisible) continue;
            SetCharAlpha(textInfo, i, 0);
        }
        storyText.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);

        // --- Top → bottom fade ---
        float[] centerY = new float[charCount];
        for (int i = 0; i < charCount; i++)
        {
            if (!textInfo.characterInfo[i].isVisible) continue;
            centerY[i] = (textInfo.characterInfo[i].topLeft.y + textInfo.characterInfo[i].bottomLeft.y) * 0.5f;
        }

        int[] order = new int[charCount];
        for (int i = 0; i < charCount; i++) order[i] = i;
        Array.Sort(order, (a, b) => centerY[b].CompareTo(centerY[a]));

        float availableStartWindow = Mathf.Max(0f, totalFadeDuration - charFadeDuration);
        float[] delays = new float[charCount];
        for (int pos = 0; pos < charCount; pos++)
        {
            int charIndex = order[pos];
            float norm = (charCount > 1) ? (float)pos / (charCount - 1) : 0f;
            delays[charIndex] = norm * availableStartWindow;
        }

        float elapsed = 0f;
        while (elapsed < totalFadeDuration)
        {
            elapsed += Time.deltaTime;

            for (int i = 0; i < charCount; i++)
            {
                if (!textInfo.characterInfo[i].isVisible) continue;
                float local = Mathf.Clamp01((elapsed - delays[i]) / Mathf.Max(0.0001f, charFadeDuration));
                float eased = Mathf.SmoothStep(0f, 1f, local);
                SetCharAlpha(textInfo, i, (byte)(eased * 255f));
            }

            storyText.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);
            yield return null;
        }

        // Ensure fully visible
        for (int i = 0; i < charCount; i++)
        {
            if (!textInfo.characterInfo[i].isVisible) continue;
            SetCharAlpha(textInfo, i, 255);
        }
        storyText.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);

        ShowContinueButton();
    }

    void ShowContinueButton()
    {
        continueButton.gameObject.SetActive(true);
        continueButton.onClick.RemoveAllListeners();

        if (index < storyLines.Length - 1)
            continueButton.onClick.AddListener(NextLine);
        else
            continueButton.onClick.AddListener(() => SceneManager.LoadScene("TERRAIN 1"));

        if (blinkRoutine != null) StopCoroutine(blinkRoutine);
        blinkRoutine = StartCoroutine(BlinkButton());
    }

    IEnumerator BlinkButton()
    {
        CanvasGroup cg = continueButton.GetComponent<CanvasGroup>();
        if (cg == null) cg = continueButton.gameObject.AddComponent<CanvasGroup>();

        while (true)
        {
            float t = 0f;
            // Fade in
            while (t < 1f)
            {
                t += Time.deltaTime / (blinkSpeed / 2f);
                cg.alpha = Mathf.Lerp(0f, 1f, t);
                yield return null;
            }
            t = 0f;
            // Fade out
            while (t < 1f)
            {
                t += Time.deltaTime / (blinkSpeed / 2f);
                cg.alpha = Mathf.Lerp(1f, 0f, t);
                yield return null;
            }
        }
    }

    void NextLine()
    {
        continueButton.gameObject.SetActive(false);
        if (blinkRoutine != null) StopCoroutine(blinkRoutine);
        if (index < storyLines.Length - 1)
        {
            index++;
            StartCoroutine(FadeInLine());
        }
    }

    void SetCharAlpha(TMP_TextInfo textInfo, int charIndex, byte alpha)
    {
        int meshIndex = textInfo.characterInfo[charIndex].materialReferenceIndex;
        int vertexIndex = textInfo.characterInfo[charIndex].vertexIndex;
        Color32[] vertexColors = textInfo.meshInfo[meshIndex].colors32;

        vertexColors[vertexIndex + 0].a = alpha;
        vertexColors[vertexIndex + 1].a = alpha;
        vertexColors[vertexIndex + 2].a = alpha;
        vertexColors[vertexIndex + 3].a = alpha;
    }
}
