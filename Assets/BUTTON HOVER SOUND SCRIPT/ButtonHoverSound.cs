using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonHoverSound : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public AudioSource audioSource;

    // When cursor enters the button
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (audioSource != null)
        {
            audioSource.Stop();  // stop any currently playing sound
            audioSource.Play();  // restart the sound from beginning
        }
    }

    // When cursor exits the button
    public void OnPointerExit(PointerEventData eventData)
    {
        if (audioSource != null)
        {
            audioSource.Stop(); // stop the sound when cursor leaves
        }
    }
}
