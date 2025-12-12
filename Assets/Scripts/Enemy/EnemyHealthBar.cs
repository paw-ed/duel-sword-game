using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class EnemyHealthBar : MonoBehaviour
{
    public EnemyHealth enemyHealth;
    public Slider healthSlider;
    public TMP_Text healthText;
    public Transform cameraTransform;

    private Canvas canvas;
    private float displayedHealth;
    public float lerpSpeed = 5f;

    void Start()
    {
        if (enemyHealth == null)
            enemyHealth = GetComponentInParent<EnemyHealth>();

        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;

        canvas = GetComponent<Canvas>();
        displayedHealth = enemyHealth.currentHealth;

        if (healthSlider != null)
        {
            healthSlider.maxValue = enemyHealth.maxHealth;
            healthSlider.value = displayedHealth;
        }

        UpdateHealthText();

        enemyHealth.OnHealthChanged += UpdateHealthUI;
        enemyHealth.OnDeathEvent += HideHealthUI;
    }

    void Update()
    {
        // Smooth lerp
        if (healthSlider != null)
        {
            displayedHealth = Mathf.Lerp(displayedHealth, enemyHealth.currentHealth, Time.deltaTime * lerpSpeed);
            healthSlider.value = displayedHealth;
        }

        // Text güncellemesi
        UpdateHealthText();

        // Billboard
        if (cameraTransform != null)
            transform.LookAt(transform.position + cameraTransform.forward);
    }

    void UpdateHealthText()
    {
        if (healthText == null || enemyHealth == null) return;

        // Float deðer çok küçükse direkt 0 yap
        int displayValue = Mathf.RoundToInt(displayedHealth);

        // Slider sýfýr olunca veya health 0 olunca text ve canvas kontrolü
        if (displayValue <= 0)
        {
            displayValue = 0;
            HideHealthUI();
        }

        healthText.text = $"{displayValue} / {enemyHealth.maxHealth}";
    }

    void UpdateHealthUI()
    {
        // Lerp Update içinde otomatik çalýþacak
    }

    void HideHealthUI()
    {
        if (canvas != null)
            canvas.enabled = false;
    }

    private void OnDestroy()
    {
        if (enemyHealth != null)
        {
            enemyHealth.OnHealthChanged -= UpdateHealthUI;
            enemyHealth.OnDeathEvent -= HideHealthUI;
        }
    }
}
