using UnityEngine;

public class ControlPopUp : MonoBehaviour
{
    public GameObject popupPanel; 

    public void ShowPopup()
    {
        popupPanel.SetActive(true);
    }

    public void HidePopup()
    {
        popupPanel.SetActive(false);
    }

    private void Start()
    {
        popupPanel.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.C))
        { 
            popupPanel.SetActive(!popupPanel.activeSelf);
        }
    }
}

