using UnityEngine;
using UnityEngine.AI;

public class EnemyAgentAI : MonoBehaviour
{
    public Transform player;
    public NavMeshAgent agent;
    public EnemyCombat combat;
    public Animator animator;

    [Header("AI Settings")]
    public float detectionRadius = 10f;
    public float attackRange = 1.6f;
    public LayerMask detectionMask; // assign Player layer or default Everything
    public bool requireLineOfSight = true;
    public Transform eyePoint; // optional, if null use transform.position + Vector3.up*1.2f

    // debug
    public bool debugLogs = true;

    void Awake()
    {
        if (agent == null) agent = GetComponent<NavMeshAgent>();
        if (combat == null) combat = GetComponent<EnemyCombat>();
        if (animator == null) animator = GetComponent<Animator>();
        if (player == null)
        {
            var pgo = GameObject.FindWithTag("Player");
            if (pgo != null) player = pgo.transform;
        }

        if (eyePoint == null) eyePoint = transform;
    }

    void Start()
    {
        if (agent == null)
        {
            Debug.LogError($"[{name}] NavMeshAgent missing!");
            enabled = false;
            return;
        }

        if (!agent.isOnNavMesh)
        {
            Debug.LogWarning($"[{name}] NavMeshAgent is NOT on a NavMesh. Bake NavMesh and ensure this object is placed on it.");
        }

        if (player == null)
        {
            Debug.LogWarning($"[{name}] Player transform not found. Make sure Player has tag \"Player\" or assign manually.");
        }

        if (combat == null)
        {
            Debug.LogWarning($"[{name}] EnemyCombat component not assigned/found.");
        }
    }

    void Update()
    {
        if (player == null || agent == null) return;

        float dist = Vector3.Distance(transform.position, player.position);

        // detection
        bool detected = false;
        if (dist <= detectionRadius)
        {
            if (requireLineOfSight)
            {
                Vector3 origin = (eyePoint != null) ? eyePoint.position : transform.position + Vector3.up * 1.2f;
                Vector3 dir = (player.position - origin).normalized;
                RaycastHit hit;
                if (Physics.Raycast(origin, dir, out hit, detectionRadius))
                {
                    if (hit.transform == player || hit.transform.IsChildOf(player))
                        detected = true;
                }
            }
            else
            {
                detected = true;
            }
        }

        if (detected)
        {
            // chasing/combat
            if (debugLogs) Debug.Log($"[{name}] Detected player. Dist={dist:0.00}");

            if (animator != null) animator.SetBool("inCombat", true);

            if (!agent.isOnNavMesh)
            {
                if (debugLogs) Debug.LogWarning($"[{name}] agent.isOnNavMesh == false (can't move).");
            }
            else
            {
                agent.isStopped = false;
                agent.SetDestination(player.position);
            }

            // if in attack range, stop and attack
            if (dist <= attackRange + 0.01f)
            {
                if (agent != null) agent.isStopped = true;
                // face player smoothly
                Vector3 lookDir = (player.position - transform.position);
                lookDir.y = 0;
                if (lookDir.sqrMagnitude > 0.01f)
                {
                    transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(lookDir.normalized), Time.deltaTime * 8f);
                }

                if (combat != null) combat.TryAttack(player);
            }
        }
        else
        {
            // lost player / idle
            if (animator != null) animator.SetBool("inCombat", false);
            if (agent != null) agent.isStopped = true;
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
