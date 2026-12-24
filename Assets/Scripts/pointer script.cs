using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class HoverButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private Button button;

    void Start()
    {
        button = GetComponent<Button>();
    }

    // When the cursor enters the button area
    public void OnPointerEnter(PointerEventData eventData)
    {
        Debug.Log("Mouse is over the button!");
        // Example: change button color
        button.image.color = Color.cyan;
    }

    // When the cursor exits the button area
    public void OnPointerExit(PointerEventData eventData)
    {
        Debug.Log("Mouse exited the button.");
        // Reset color
        button.image.color = Color.white;
    }
}
