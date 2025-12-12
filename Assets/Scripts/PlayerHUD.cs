using UnityEngine;
using TMPro;

public class PlayerHUD : MonoBehaviour
{
    public Health playerHealth;
    public TextMeshProUGUI healthText;

    void Update()
    {
        if (playerHealth)
            healthText.text = $"HP: {playerHealth.Current}";
    }
}
