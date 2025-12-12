using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour
{
    public int maxHealth = 100;
    public UnityEvent onDeath;

    int current;

    void Awake() => current = maxHealth;
    public int Current => current;

    public void TakeDamage(int amount)
    {
        if (current <= 0) return;
        current -= Mathf.Max(1, amount);
        if (current <= 0) Die();
    }

    void Die()
    {
        onDeath?.Invoke();
        Destroy(gameObject, 0.1f);
    }
}
