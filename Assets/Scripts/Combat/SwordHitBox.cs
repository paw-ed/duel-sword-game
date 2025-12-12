using System.Collections.Generic;
using UnityEngine;

public class SwordHitBox : MonoBehaviour
{
    public int damage = 25;
    public LayerMask hitLayers;

    private HashSet<Transform> alreadyHit = new HashSet<Transform>();
    private Collider col;

    void Awake()
    {
        col = GetComponent<Collider>();
        if (col != null)
        {
            col.isTrigger = true;
            col.enabled = false;
        }
    }

    private void Update()
    {
        if (col != null && !col.enabled && alreadyHit.Count > 0)
        {
            alreadyHit.Clear();
        }
    }

    public void OpenHitbox()
    {
        alreadyHit.Clear();
        if (col != null) col.enabled = true;
    }

    public void CloseHitbox()
    {
        if (col != null) col.enabled = false;
        alreadyHit.Clear();
    }

    void OnTriggerEnter(Collider other)
    {
        if ((hitLayers.value & (1 << other.gameObject.layer)) == 0) return;

        var enemyHealth = other.GetComponentInParent<EnemyHealth>();
        if (enemyHealth == null) return;

        if (alreadyHit.Contains(enemyHealth.transform)) return;
        alreadyHit.Add(enemyHealth.transform);

        Vector3 hitPoint = other.ClosestPoint(transform.position);
        enemyHealth.TakeDamage(damage, transform.root, hitPoint);

        Debug.Log($"Sword hit {enemyHealth.name}");
    }
}
