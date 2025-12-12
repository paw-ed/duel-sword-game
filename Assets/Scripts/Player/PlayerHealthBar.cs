using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerHealthBar : MonoBehaviour
{
    public PlayerHealth playerHealth;
    public Slider healthSlider;
    public TMP_Text healthText;
    public Transform cameraTransform;

    private Canvas canvas;
    private float displayedHealth;
    public float lerpSpeed = 5f;

    void Start()
    {
        if (playerHealth == null)
            playerHealth = GetComponentInParent<PlayerHealth>();

        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;

        canvas = GetComponent<Canvas>();
        displayedHealth = playerHealth.currentHealth;

        if (healthSlider != null)
        {
            healthSlider.maxValue = playerHealth.maxHealth;
            healthSlider.value = displayedHealth;
        }

        UpdateHealthText();

        playerHealth.OnHealthChanged += UpdateHealthUI;
        playerHealth.OnDeathEvent += HideHealthUI;
    }

    void Update()
    {
        if (healthSlider != null)
        {
            displayedHealth = Mathf.Lerp(displayedHealth, playerHealth.currentHealth, Time.deltaTime * lerpSpeed);
            healthSlider.value = displayedHealth;
        }

        UpdateHealthText();

        if (cameraTransform != null)
            transform.LookAt(transform.position + cameraTransform.forward);
    }

    void UpdateHealthText()
    {
        if (healthText == null || playerHealth == null) return;

        int displayValue = Mathf.RoundToInt(displayedHealth);
        if (displayValue <= 0)
        {
            displayValue = 0;
            HideHealthUI();
        }

        healthText.text = $"{displayValue} / {playerHealth.maxHealth}";
    }

    void UpdateHealthUI()
    {
        // Event tetiklenince lerp Update içinde smooth olarak çalýþacak
    }

    void HideHealthUI()
    {
        if (canvas != null)
            canvas.enabled = false;
    }

    private void OnDestroy()
    {
        if (playerHealth != null)
        {
            playerHealth.OnHealthChanged -= UpdateHealthUI;
            playerHealth.OnDeathEvent -= HideHealthUI;
        }
    }
}
