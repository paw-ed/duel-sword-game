using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class EnemyCombat : MonoBehaviour
{
    public Animator animator;
    public NavMeshAgent agent;
    public Collider weaponHitbox;
    public GameObject bloodPrefab;
    public GameObject blockSparkPrefab; // kalkan çarpma efekti için

    [Header("Combat Settings")]
    public float attackRange = 1.6f;
    public int attackDamage = 20;
    public float attackCooldown = 1.2f;
    public float blockChance = 0.15f;
    public float blockDuration = 3f;

    float lastAttackTime = -99f;
    bool isDead = false;
    public bool IsBlocking { get; private set; } = false;

    public bool debugLogs = true;
    private Coroutine blockRoutine;

    public AudioSource audioSource;
    public AudioClip BlockClip;
    void Awake()
    {
        if (animator == null) animator = GetComponent<Animator>();
        if (agent == null) agent = GetComponent<NavMeshAgent>();
        if (weaponHitbox != null) weaponHitbox.enabled = false;
    }

    void Update()
    {
        if (isDead) return;
        if (animator != null && agent != null)
            animator.SetFloat("speed", agent.velocity.magnitude);
    }

    public void TryAttack(Transform target = null)
    {
        if (isDead) return;
        if (Time.time - lastAttackTime < attackCooldown) return;
        lastAttackTime = Time.time;

        if (Random.value < blockChance)
        {
            StartBlock();
            return;
        }

        if (animator != null)
        {
            if (debugLogs) Debug.Log($"[{name}] Trigger Attack");
            animator.SetTrigger("Attack");
        }
    }

    public void StartBlock()
    {
        if (IsBlocking || isDead) return;

        IsBlocking = true;
        animator.SetBool("isBlocking", true);

        if (debugLogs) Debug.Log($"[{name}] started blocking for {blockDuration} seconds");

        if (blockRoutine != null) StopCoroutine(blockRoutine);
        blockRoutine = StartCoroutine(BlockTimer());
    }

    public void StopBlock()
    {
        if (!IsBlocking) return;

        IsBlocking = false;
        animator.SetBool("isBlocking", false);

        if (debugLogs) Debug.Log($"[{name}] stopped blocking");

        if (blockRoutine != null)
        {
            StopCoroutine(blockRoutine);
            blockRoutine = null;
        }
    }

    IEnumerator BlockTimer()
    {
        yield return new WaitForSeconds(blockDuration);
        StopBlock();
    }

    // Animation events
    public void OpenHitbox() { if (weaponHitbox != null) weaponHitbox.enabled = true; }
    public void CloseHitbox() { if (weaponHitbox != null) weaponHitbox.enabled = false; }
    public void OnAttackEnd() { }

    // Damage geldiðinde çaðrýlýr (Health üzerinden)
    public void OnDamageTaken(Transform attacker, Vector3 hitPoint)
    {
        if (isDead) return;

        if (animator != null)
        {
            animator.SetTrigger("Hit");
            if (debugLogs) Debug.Log($"[{name}] play Hit anim.");
        }

        if (bloodPrefab != null)
        {
            var go = Instantiate(bloodPrefab, hitPoint, Quaternion.LookRotation(transform.position - hitPoint));
            Destroy(go, 2f);
        }

        if (agent != null) StartCoroutine(TemporaryStagger(0.25f));
    }

    //Bloklandýðýnda çaðrýlýr
    public void OnBlockHit(Vector3 hitPoint)
    {
        if (blockSparkPrefab != null)
        {
            var sparks = Instantiate(blockSparkPrefab, hitPoint, Quaternion.identity);
            Destroy(sparks, 1.5f);
            audioSource.PlayOneShot(BlockClip);
        }
        if (debugLogs) Debug.Log($"[{name}] sparks spawned (blocked attack).");
    }

    IEnumerator TemporaryStagger(float t)
    {
        if (agent != null)
        {
            agent.isStopped = true;
            yield return new WaitForSeconds(t);
            if (!isDead) agent.isStopped = false;
        }
    }

    public void OnDeath()
    {
        if (isDead) return;
        isDead = true;

        StopBlock();

        if (animator != null)
        {
            animator.SetBool("isDead", true);
            animator.SetLayerWeight(animator.GetLayerIndex("Combat"), 0f);
        }

        if (agent != null)
        {
           // agent.isStopped = true;
            agent.enabled = false;
            gameObject.GetComponent<EnemyCombat>().enabled = false;
            gameObject.GetComponent<EnemyAgentAI>().enabled = false;
            gameObject.GetComponent<CapsuleCollider>().enabled = false;
            
        }

        if (weaponHitbox != null)
            weaponHitbox.enabled = false;

        Debug.Log($"{name} OnDeath triggered");
    }
}
