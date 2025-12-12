using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    public Transform target;                  // Player

    [Header("Offset & Angle")]
    public Vector3 offset = new Vector3(0f, 1.9f, -3.8f);
    public Vector3 euler = new Vector3(12f, 0f, 0f);

    [Header("Smoothing")]
    public float positionLerp = 12f;          // 8–15 arasý yumuþatma
    public float rotationLerp = 12f;

    [Header("Parenting (opsiyonel)")]
    public bool autoParentToTarget = false;   // true yaparsan kamera otomatik Player’ýn child’ý olur

    void Start()
    {
        if (!target)
        {
            var pl = GameObject.FindGameObjectWithTag("Player");
            if (pl) target = pl.transform;
        }

        if (autoParentToTarget && target && transform.parent != target)
            transform.SetParent(target);
    }

    void LateUpdate()
    {
        if (!target) return;

        // Hedef konum/rotasyon (child olsa da olmasa da çalýþýr)
        Vector3 desiredPos = target.TransformPoint(offset);
        Quaternion desiredRot = target.rotation * Quaternion.Euler(euler);

        // Yumuþak geçiþ
        transform.position = Vector3.Lerp(transform.position, desiredPos, positionLerp * Time.deltaTime);
        transform.rotation = Quaternion.Slerp(transform.rotation, desiredRot, rotationLerp * Time.deltaTime);
    }
}
