using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerAttack : MonoBehaviour
{
    public Camera cam;                       // atanmazsa Awake'de bulunur
    public float attackRate = 2.5f;          // saniyede ~2.5 darbe
    public float attackRange = 1.4f;         // oyuncunun önünde merkez uzaklýðý
    public float attackRadius = 1.0f;        // darbe yarýçapý
    public int damage = 25;
    public LayerMask hittableMask;           // Enemy layer

    float nextTime;
    Animator anim;

    void Awake()
    {
        anim = GetComponent<Animator>();
        if (!cam) cam = Camera.main;
        if (hittableMask.value == 0)         // atanmadýysa güvenlik
            hittableMask = LayerMask.GetMask("Enemy");
    }

    void Update()
    {
        if (Time.time < nextTime) return;

        // Sol týk veya F
        if (!(Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.F))) return;
        if (EventSystem.current && EventSystem.current.IsPointerOverGameObject()) return;

        nextTime = Time.time + 1f / attackRate;

        // Oyuncunun önünde bir nokta oluþtur
        Vector3 origin = transform.position + Vector3.up * 1.0f + transform.forward * attackRange;

        // Daire alanýnda düþman ara
        const int MAX = 8;
        Collider[] hits = new Collider[MAX];
        int count = Physics.OverlapSphereNonAlloc(origin, attackRadius, hits, hittableMask, QueryTriggerInteraction.Ignore);

        bool hitSomething = false;
        for (int i = 0; i < count; i++)
        {
            var hp = hits[i].GetComponentInParent<Health>();
            if (hp != null) { hp.TakeDamage(damage); hitSomething = true; }
        }

        if (hitSomething) anim?.SetTrigger("DoAttack"); // saldýrý animini tetikle (varsa)
        if (hitSomething) anim?.SetTrigger("DoAttack"); // saldýrý animini tetikle (varsa)

#if UNITY_EDITOR
        Debug.DrawLine(transform.position + Vector3.up, origin, Color.red, 0.25f);
        for (int i = 0; i < 18; i++)
        {
            float a0 = i * 20 * Mathf.Deg2Rad, a1 = (i + 1) * 20 * Mathf.Deg2Rad;
            Vector3 p0 = origin + new Vector3(Mathf.Cos(a0), 0, Mathf.Sin(a0)) * attackRadius;
            Vector3 p1 = origin + new Vector3(Mathf.Cos(a1), 0, Mathf.Sin(a1)) * attackRadius;
            Debug.DrawLine(p0, p1, Color.yellow, 0.25f);
        }
#endif
    }
}
