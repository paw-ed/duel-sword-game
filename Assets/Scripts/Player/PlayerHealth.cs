using UnityEngine;
using System;
using StarterAssets;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public int maxHealth = 100;
    public int currentHealth;

    [Header("References")]
    public Animator animator; // death animasyonunu tetiklemek için
    public PlayerHealthBar healthBar; // UI scripti

    bool isDead = false;

    // Events
    public Action OnHealthChanged;
    public Action OnDeathEvent;

    public AudioSource audioSource;
    public AudioClip dieClip;
    public AudioClip TakeDamageClip;
    void Awake()
    {
        currentHealth = maxHealth;
        if (animator == null) animator = GetComponent<Animator>();
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;
        if (currentHealth < 0) currentHealth = 0;

        Debug.Log($"Player TakeDamage: {damage} -> HP = {currentHealth}");
        OnHealthChanged?.Invoke();

        // Hasar alýndýðýnda Hit animasyonu
        if (animator != null && !isDead)
            animator.SetTrigger("Hit");

        audioSource.PlayOneShot(TakeDamageClip);

        if (currentHealth <= 0)
            Die();
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;

        if (animator != null)
            animator.SetTrigger("Death");

        gameObject.GetComponent<ThirdPersonController>().enabled = false;
        gameObject.GetComponent<TwoHitCombo>().enabled = false;
        audioSource.PlayOneShot(dieClip);
        Invoke("SceneReload", 5f);
        OnDeathEvent?.Invoke();
        Debug.Log("Player DIED");
    }

    public void SceneReload()
    {
        SceneManager.LoadScene("Village");
    }
}
