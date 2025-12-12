using System.Collections.Generic;
using UnityEngine;

public class PlayerSwordHitBox : MonoBehaviour
{
    public int damage = 20; // Enemy vuruþ gücü
    public LayerMask playerLayer;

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

    void Update()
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
        if ((playerLayer.value & (1 << other.gameObject.layer)) == 0) return;

        var playerHealth = other.GetComponentInParent<PlayerHealth>();
        if (playerHealth == null) return;

        if (alreadyHit.Contains(playerHealth.transform)) return;
        alreadyHit.Add(playerHealth.transform);

        playerHealth.TakeDamage(damage);
        Debug.Log($"Player hit, damage={damage}");
    }
}
