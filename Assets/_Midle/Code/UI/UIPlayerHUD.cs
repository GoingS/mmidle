using UnityEngine;
using UnityEngine.UI;

public class UIPlayerHUD : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private Slider healthBar;
    [SerializeField] private Text healthText;

    [Header("Currency")]
    [SerializeField] private Text goldText;

    public void UpdateHealth(int current, int max)
    {
        if (healthBar != null)
            healthBar.value = (float)current / max;

        if (healthText != null)
            healthText.text = $"{current}/{max}";
    }

    public void UpdateGold(int amount)
    {
        if (goldText != null)
            goldText.text = amount.ToString();
    }
}
