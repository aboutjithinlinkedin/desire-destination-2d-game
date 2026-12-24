using UnityEngine;
using UnityEngine.UI;

public class EnemyBarHealth : MonoBehaviour
{
    public Slider slider;
    public Gradient gradient;
    public Image fill;

    public void SetMaxHealth(int health)
    {
        slider.maxValue = health;
        slider.value = health;

        if (fill != null && gradient != null)
        {
            fill.color = gradient.Evaluate(1f);
        }
        else
        {
            Debug.LogWarning("Missing 'fill' or 'gradient' in EnemyBarHealth (SetMaxHealth)");
        }
    }

    public void SetHealth(int health)
    {
        Debug.Log("SetHealth called with health: " + health);
        slider.value = health;

        if (fill != null && gradient != null)
        {
            fill.color = gradient.Evaluate(slider.normalizedValue);
        }
        else
        {
            Debug.LogWarning("Missing 'fill' or 'gradient' in EnemyBarHealth (SetHealth)");
        }
    }
}
