using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class DamageFlash : MonoBehaviour
{
    public Image damageImage;
    public float flashDuration = 0.2f;
    public Color flashColor = new Color(1f, 0f, 0f, 0.4f); // Red flash color

    private Coroutine flashRoutine;

    private void Start()
    {
        if (damageImage != null)
            damageImage.color = Color.clear;
    }

    public void Flash()
    {
        if (flashRoutine != null)
            StopCoroutine(flashRoutine);

        flashRoutine = StartCoroutine(FlashRoutine());
    }

    private IEnumerator FlashRoutine()
    {
        damageImage.color = flashColor;

        float elapsedTime = 0f;
        Color startColor = flashColor;
        Color endColor = new Color(flashColor.r, flashColor.g, flashColor.b, 0f);

        while (elapsedTime < flashDuration)
        {
            elapsedTime += Time.deltaTime;
            damageImage.color = Color.Lerp(startColor, endColor, elapsedTime / flashDuration);
            yield return null;
        }

        damageImage.color = Color.clear;
        flashRoutine = null;
    }
}
