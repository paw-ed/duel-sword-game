using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public int maxHealth = 100;
    public int currentHealth;
    public EnemyCombat combat;

    bool isDead = false;


    public System.Action OnHealthChanged;
    public System.Action OnDeathEvent;

    public AudioSource audioSource;
    public AudioClip DieClip;
    public AudioClip DamageHitClip;
    void Awake()
    {
        currentHealth = maxHealth;
        if (combat == null) combat = GetComponent<EnemyCombat>();
    }

    public void TakeDamage(int damage, Transform attacker = null, Vector3 hitPoint = default)
    {
        if (isDead) return;

        // Eðer blok aktifse hasar engellensin
        if (combat != null && combat.IsBlocking)
        {
            Debug.Log($"[{name}] blocked the hit!");
            combat.OnBlockHit(hitPoint); // spark efekti vs
            return;
        }
        audioSource.PlayOneShot(DamageHitClip);
        currentHealth -= damage;
        Debug.Log($"[{name}] TakeDamage: {damage} -> HP = {currentHealth}");
        OnHealthChanged?.Invoke();
        if (currentHealth > 0)
        {
            // combat animasyonlarý + kan efekti
            if (combat != null)
                combat.OnDamageTaken(attacker, hitPoint);
        }
        else
        {
            Die();
        }
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;
        FinishLevel.Instance.DeathEnemy();
        Debug.Log($"[{name}] DIED");
        audioSource.PlayOneShot(DieClip);
        if (combat != null) combat.OnDeath();
    }
}
