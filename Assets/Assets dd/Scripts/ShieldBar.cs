using UnityEngine;
using UnityEngine.UI;

public class ShieldBar : MonoBehaviour
{
    public Slider slider;
    public Gradient gradient;
    public Image fill;

    // Set the maximum possible shield
    public void SetMaxShield(int maxShield)
    {
        slider.minValue = 0;
        slider.maxValue = maxShield;
        slider.value = 0; // Start at 0

        fill.color = gradient.Evaluate(0f); 
    }

    // Update the current shield value
    public void SetShield(int shield)
    {
        slider.value = shield;
        fill.color = gradient.Evaluate(slider.normalizedValue);
    }
}
