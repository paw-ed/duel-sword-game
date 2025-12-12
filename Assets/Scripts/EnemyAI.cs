using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAI : MonoBehaviour
{
    [Header("References")]
    public Transform target;              // Player; boþsa Start'ta tag ile bulunur

    [Header("Perception")]
    public float sightRange = 15f;        // oyuncuyu görme uzaklýðý
    public float loseSightRange = 20f;    // görünce kaybetme eþiði (histerezis)

    [Header("Combat")]
    public float attackRange = 1.7f;      // yakýn dövüþ mesafesi
    public int damage = 10;               // vuruþ baþýna hasar
    public float attackCooldown = 1.0f;   // saldýrý arasý bekleme

    private NavMeshAgent agent;
    private float nextAttackTime;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false; // NavMeshAgent’ýn rotasyonunu kapat, kendimiz çeviriyoruz
        if (agent.stoppingDistance < attackRange)
            agent.stoppingDistance = Mathf.Max(attackRange * 0.9f, agent.radius + 0.1f);
    }

    void Start()
    {
        if (!target)
        {
            var player = GameObject.FindGameObjectWithTag("Player");
            if (player) target = player.transform;
        }
    }

    void Update()
    {
        if (!target) { agent.isStopped = true; return; }

        float d = Vector3.Distance(transform.position, target.position);

        // Görüþteyse kovala; çok uzaklaþýrsa býrak
        if (d <= sightRange || (agent.hasPath && d <= loseSightRange))
        {
            if (d > attackRange)
            {
                agent.isStopped = false;
                agent.SetDestination(target.position);
            }
            else
            {
                agent.isStopped = true;
                TryAttack();
            }

            // Yumuþak yüz çevirme
            Vector3 dir = target.position - transform.position;
            dir.y = 0f;
            if (dir.sqrMagnitude > 0.0001f)
            {
                Quaternion look = Quaternion.LookRotation(dir);
                transform.rotation = Quaternion.Slerp(transform.rotation, look, 10f * Time.deltaTime);
            }
        }
        else
        {
            agent.isStopped = true;
        }
    }

    void TryAttack()
    {
        if (Time.time < nextAttackTime) return;
        nextAttackTime = Time.time + attackCooldown;

        // Hedefte Health varsa hasar ver
        var hp = target.GetComponent<Health>();
        if (hp) hp.TakeDamage(damage);

        // Saldýrý animasyonu tetiklemek istersen:
        // GetComponent<Animator>()?.SetTrigger("Attack");
    }

#if UNITY_EDITOR
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow; Gizmos.DrawWireSphere(transform.position, sightRange);
        Gizmos.color = Color.red; Gizmos.DrawWireSphere(transform.position, attackRange);
    }
#endif
}
